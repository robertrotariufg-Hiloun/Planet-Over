using System.Collections;
using UnityEngine;

public class ReptilianEnemy : MonoBehaviour
{
    private enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Search,
        ReturnSpawn
    }

    [Header("Comportament")]
    [SerializeField] private bool canPatrol = true;
    [SerializeField] private bool canAttack = true;

    [Header("Detecció")]
    [SerializeField] private float detectionRadius = 6f;
    [SerializeField, Range(0, 360)] private float viewAngle = 90f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Moviment")]
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolWaitTime = 2f;

    [Header("Cerca")]
    [SerializeField] private float lookAroundTime = 3f;
    [SerializeField] private float lookAngle = 60f;
    [SerializeField] private GameObject searchIcon;

    [Header("DROP")]
    [SerializeField] private GameObject dropMeat;
    [SerializeField, Range(0, 100)] private float dropChance = 30f;
    [SerializeField] private TipoRecurso dropResource;

    [Header("Atacs")]
    [SerializeField] private ReptilianAttack meleeAttack;
    [SerializeField] private ReptilianRangedAttack rangedAttack;

    [Header("Referències")]
    [SerializeField] private Transform visual;
    [SerializeField] private Animator animator;

    [Header("Vida")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Efecte de dany")]
    [SerializeField] private float flashDuration = 0.1f;

    [Header("Knockback")]
    [SerializeField] private float knockbackDuration = 0.15f;

    [Header("Mort")]
    [SerializeField] private float deathFadeDuration = 1f;

    [Header("Daño por contacto")]
    [SerializeField] private float contactDamage = 5f;
    [SerializeField] private float contactKnockback = 150f;
    [SerializeField] private float contactCooldown = 1f;

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoAviso;
    [SerializeField] private AudioClip[] sonidosGolpe;
    [SerializeField] private AudioClip sonidoMuerte;
    [SerializeField] private float tiempoEntreAvisos = 4f;

    private float proximoAviso;
    private float contactTimer;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private PlayerController playerController;
    private EnemyState currentState;

    private Vector2 facingDirection = Vector2.down;
    private Vector2 lastKnownPosition;
    private Vector2 originalFacingDirection;
    private Vector2 spawnPosition;

    private int currentPatrolPoint;
    private int lookDirection = 1;

    private float currentHealth;
    private float waitTimer;
    private float lookTimer;
    private float knockbackTimer;

    private bool waiting;
    private bool searching;
    private bool isDead;

    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (visual == null)
            visual = transform;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        spriteRenderer = visual.GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        currentHealth = maxHealth;
        spawnPosition = transform.position;

        if (searchIcon != null)
            searchIcon.SetActive(false);

        lastKnownPosition = transform.position;

        currentState = canPatrol && HasPatrolPoints()
            ? EnemyState.Patrol
            : EnemyState.Idle;

        UpdateVisual(facingDirection);

        playerController = FindObjectOfType<PlayerController>();
    }

    private void Update()
    {
        if (isDead)
            return;

        contactTimer -= Time.deltaTime;
        if (PlayerMuerto())
        {
            player = null;
            HideSearchIcon();
            return;
        }

        if (canAttack)
        {
            DetectPlayer();
        }
        else
        {
            player = null;
            HideSearchIcon();

            currentState = canPatrol && HasPatrolPoints()
                ? EnemyState.Patrol
                : EnemyState.Idle;
        }
    }

    private void FixedUpdate()
    {
        if (isDead)
            return;

        if (PlayerMuerto())
        {
            StopMovement();
            return;
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        switch (currentState)
        {
            case EnemyState.Idle:
                StopMovement();
                break;

            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                ChasePlayer();
                break;

            case EnemyState.Search:
                SearchLastPosition();
                break;

            case EnemyState.ReturnSpawn:
                ReturnToSpawn();
                break;
        }
    }

    private void DetectPlayer()
    {
        player = null;

        Collider2D[] targets = Physics2D.OverlapCircleAll(
            transform.position,
            detectionRadius,
            playerLayer
        );

        foreach (Collider2D target in targets)
        {
            Vector2 direction =
                (Vector2)target.transform.position -
                (Vector2)transform.position;

            float angle = Vector2.Angle(facingDirection, direction);

            if (angle > viewAngle / 2f)
                continue;

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                direction.normalized,
                direction.magnitude,
                obstacleLayer
            );

            if (hit.collider != null)
                continue;

            player = target.transform;
            lastKnownPosition = player.position;

            if (currentState != EnemyState.Chase && Time.time >= proximoAviso)
            {
                proximoAviso = Time.time + tiempoEntreAvisos;
                SonidoMundo.Sonar(sonidoAviso, transform.position);
            }

            currentState = EnemyState.Chase;
            searching = false;

            HideSearchIcon();
            return;
        }

        if (currentState == EnemyState.Chase)
        {
            currentState = EnemyState.Search;
            originalFacingDirection = facingDirection;
            searching = false;

            ShowSearchIcon();
        }
    }

    private void ChasePlayer()
    {
        if (player == null)
        {
            currentState = EnemyState.Search;
            ShowSearchIcon();
            return;
        }

        Vector2 direction = (Vector2)player.position - rb.position;
        float distance = direction.magnitude;

        if (direction.sqrMagnitude > 0.001f)
        {
            facingDirection = direction.normalized;
            UpdateVisual(facingDirection);
        }

        if (rangedAttack != null)
        {
            if (distance > rangedAttack.AttackRange)
            {
                Move(direction.normalized);
            }
            else
            {
                StopMovement();
                rangedAttack.TryAttack(facingDirection);
            }
        }
        else if (meleeAttack != null)
        {
            if (distance <= meleeAttack.AttackRange)
            {
                StopMovement();
                meleeAttack.TryAttack(facingDirection);
            }
            else
            {
                Move(direction.normalized);
            }
        }
        else
        {
            Move(direction.normalized);
        }

        lastKnownPosition = player.position;
    }

    private void SearchLastPosition()
    {
        if (!searching)
        {
            Vector2 direction = lastKnownPosition - rb.position;

            if (direction.magnitude > 0.15f)
            {
                Move(direction.normalized);
            }
            else
            {
                StopMovement();

                searching = true;
                lookTimer = lookAroundTime;
                lookDirection = 1;
                originalFacingDirection = facingDirection;
            }

            return;
        }

        StopMovement();

        lookTimer -= Time.fixedDeltaTime;

        float angle = lookDirection * lookAngle;

        facingDirection =
            Quaternion.Euler(0, 0, angle) *
            originalFacingDirection;

        UpdateVisual(facingDirection);

        if (lookTimer <= 0f)
        {
            lookDirection *= -1;
            lookTimer = lookAroundTime / 2f;

            if (lookDirection == 1)
            {
                searching = false;
                HideSearchIcon();

                currentState = canPatrol && HasPatrolPoints()
                    ? EnemyState.Patrol
                    : EnemyState.ReturnSpawn;
            }
        }
    }

    private void Patrol()
    {
        if (!canPatrol || !HasPatrolPoints())
        {
            currentState = EnemyState.Idle;
            StopMovement();
            return;
        }

        if (waiting)
        {
            StopMovement();
            waitTimer -= Time.fixedDeltaTime;

            if (waitTimer <= 0f)
            {
                waiting = false;
                currentPatrolPoint =
                    (currentPatrolPoint + 1) % patrolPoints.Length;
            }

            return;
        }

        Vector2 target = patrolPoints[currentPatrolPoint].position;
        Vector2 direction = target - rb.position;

        if (direction.magnitude < 0.15f)
        {
            waiting = true;
            waitTimer = patrolWaitTime;
            StopMovement();
            return;
        }

        Move(direction.normalized);
    }

    private void ReturnToSpawn()
    {
        Vector2 direction = spawnPosition - rb.position;

        if (direction.magnitude < 0.15f)
        {
            StopMovement();
            currentState = EnemyState.Idle;
            return;
        }

        Move(direction.normalized);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead || contactTimer > 0f || !collision.gameObject.CompareTag("Player"))
            return;

        contactTimer = contactCooldown;

        PlayerController target = collision.gameObject.GetComponent<PlayerController>();
        Vector2 direction = (collision.transform.position - transform.position).normalized;

        target.TakeDamage(contactDamage);
        target.KnockBack(contactKnockback, direction);
    }

    private void Move(Vector2 direction)
    {
        facingDirection = direction;
        rb.linearVelocity = direction * movementSpeed;
        UpdateVisual(direction);
        UpdateMovementAnimation();
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
        UpdateMovementAnimation();
    }

    private void UpdateVisual(Vector2 direction)
    {
        if (animator == null || direction.sqrMagnitude < 0.001f)
            return;

        int directionValue;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            directionValue = direction.x > 0 ? 3 : 2;
        else
            directionValue = direction.y > 0 ? 1 : 0;

        animator.SetInteger("Direction", directionValue);
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth > 0)
            SonidoMundo.SonarAleatorio(sonidosGolpe, transform.position);

        PlayerController attackingPlayer = FindObjectOfType<PlayerController>();

        if (attackingPlayer != null)
        {
            Vector2 direction =
                (Vector2)attackingPlayer.transform.position -
                (Vector2)transform.position;

            if (direction.sqrMagnitude > 0.001f)
            {
                facingDirection = direction.normalized;
                UpdateVisual(facingDirection);
            }
        }

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(DamageFlash());

        if (currentHealth <= 0)
            Die();
    }

    public void KnockBack(float force, Vector2 direction)
    {
        if (isDead)
            return;

        knockbackTimer = knockbackDuration;

        rb.linearVelocity = Vector2.zero;

        rb.AddForce(
            direction.normalized * force * rb.mass,
            ForceMode2D.Impulse
        );

    }

    private IEnumerator DamageFlash()
    {
        if (spriteRenderer == null)
            yield break;

        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(flashDuration);

        if (!isDead)
            spriteRenderer.color = originalColor;

        flashCoroutine = null;
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        SonidoMundo.Sonar(sonidoMuerte, transform.position);

        StopMovement();

        rb.simulated = false;

        if (animator != null)
            animator.enabled = false;

        if (meleeAttack != null)
            meleeAttack.enabled = false;

        if (rangedAttack != null)
            rangedAttack.enabled = false;

        ReptilianWeaponHitbox hitbox =
            GetComponentInChildren<ReptilianWeaponHitbox>();

        if (hitbox != null)
            hitbox.enabled = false;

        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
            col.enabled = false;

        if (searchIcon != null)
            searchIcon.SetActive(false);

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        DropResource();

        StartCoroutine(DeathFade());
    }

    private void DropResource()
    {
        float chance = Random.Range(0f, 100f);

        if (dropMeat == null)
        {
            Debug.LogWarning("No hi ha prefab de drop assignat!");
            return;
        }

        if (chance < dropChance)
        {
            GameObject drop = Instantiate(
                dropMeat,
                transform.position,
                Quaternion.identity
            );

            ResourceDrop resource = drop.GetComponent<ResourceDrop>();

            if (resource != null)
            {
                resource.SetResourceType(dropResource);
                Debug.Log("DROP GENERAT: " + dropResource);
            }
        }
        else
        {
            Debug.Log("Aquest enemic no ha deixat cap drop.");
        }
    }

    private IEnumerator DeathFade()
    {
        if (spriteRenderer == null)
        {
            Destroy(gameObject);
            yield break;
        }

        Color color = spriteRenderer.color;
        float timer = 0f;

        while (timer < deathFadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(
                color.a,
                0f,
                timer / deathFadeDuration
            );

            spriteRenderer.color = new Color(
                color.r,
                color.g,
                color.b,
                alpha
            );

            yield return null;
        }

        Destroy(gameObject);
    }

    private bool HasPatrolPoints()
    {
        return patrolPoints != null && patrolPoints.Length > 0;
    }

    private bool PlayerMuerto()
    {
        return playerController != null && playerController.isDead;
    }

    private void ShowSearchIcon()
    {
        if (searchIcon != null)
            searchIcon.SetActive(true);
    }

    private void HideSearchIcon()
    {
        if (searchIcon != null)
            searchIcon.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Vector3 left =
            Quaternion.Euler(0, 0, viewAngle / 2f) *
            Vector3.down;

        Vector3 right =
            Quaternion.Euler(0, 0, -viewAngle / 2f) *
            Vector3.down;

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, left * detectionRadius);
        Gizmos.DrawRay(transform.position, right * detectionRadius);
    }

    private void UpdateMovementAnimation()
    {
        if (animator == null)
            return;

        bool isMoving = rb.linearVelocity.sqrMagnitude > 0.01f;
        animator.SetBool("Moving", isMoving);
    }
}