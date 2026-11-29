
using UnityEngine;

public class ReptilianEnemy : MonoBehaviour
{
    private enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Search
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

    [Header("Atacs")]
    [SerializeField] private ReptilianAttack meleeAttack;
    [SerializeField] private ReptilianRangedAttack rangedAttack;

    [Header("Referències")]
    [SerializeField] private Transform visual;

    private Rigidbody2D rb;
    private Transform player;
    private EnemyState currentState;

    private Vector2 facingDirection = Vector2.down;
    private Vector2 lastKnownPosition;
    private Vector2 originalFacingDirection;

    private int currentPatrolPoint;
    private int lookDirection = 1;

    private float waitTimer;
    private float lookTimer;

    private bool waiting;
    private bool searching;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (visual == null)
            visual = transform;

        if (searchIcon != null)
            searchIcon.SetActive(false);

        lastKnownPosition = transform.position;

        currentState = canPatrol && patrolPoints.Length > 0
            ? EnemyState.Patrol
            : EnemyState.Idle;
    }

    private void Update()
    {
        if (canAttack)
        {
            DetectPlayer();
        }
        else
        {
            player = null;
            HideSearchIcon();

            currentState = canPatrol && patrolPoints.Length > 0
                ? EnemyState.Patrol
                : EnemyState.Idle;
        }
    }

    private void FixedUpdate()
    {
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
        }
    }

    // Detecta el jugador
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

    // Persegueix i ataca el jugador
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

        // Atac a distància
        if (rangedAttack != null)
        {
            float preferredDistance = rangedAttack.AttackRange;
            float minimumDistance = rangedAttack.MinimumRange;

            if (distance > preferredDistance)
            {
                Move(direction.normalized);
            }
            else if (distance < minimumDistance)
            {
                Move(-direction.normalized);
            }
            else
            {
                StopMovement();
                rangedAttack.TryAttack(facingDirection);
            }
        }
        // Atac cos a cos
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

    // Busca l'última posició coneguda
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

                currentState = canPatrol && patrolPoints.Length > 0
                    ? EnemyState.Patrol
                    : EnemyState.Idle;
            }
        }
    }

    // Patrulla entre punts
    private void Patrol()
    {
        if (!canPatrol || patrolPoints.Length == 0)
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

    private void Move(Vector2 direction)
    {
        facingDirection = direction;
        rb.linearVelocity = direction * movementSpeed;
        UpdateVisual(direction);
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void UpdateVisual(Vector2 direction)
    {
        if (visual == null)
            return;

        if (direction.x < -0.01f)
            visual.localScale = new Vector3(-1, 1, 1);
        else if (direction.x > 0.01f)
            visual.localScale = Vector3.one;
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
            (Vector3)facingDirection;

        Vector3 right =
            Quaternion.Euler(0, 0, -viewAngle / 2f) *
            (Vector3)facingDirection;

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, left * detectionRadius);
        Gizmos.DrawRay(transform.position, right * detectionRadius);
    }
}
