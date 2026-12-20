
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField]
    private float speed;

    [Header("Vida")]
    public float maxLife;
    public float currentLife;
    public bool isDead = false;
    private Text vidaText;

    [Header("Ataque")]
    public float baseDamage;
    public float damage;
    public float damage_2 = 1f;
    [SerializeField]
    private bool canAttack = true;
    [SerializeField]
    private bool isPlayer2;

    [Header("Arma")]
    [SerializeField]
    private Transform weaponPivot;
    [SerializeField]
    private float turnSpeed = 900f;

    [Header("Hambre")]
    public float maxHunger = 100f;
    public float currentHunger = 100f;
    [SerializeField]
    private float hungerPS = 0.5f;      // Por segundo
    [SerializeField]
    private float hungerPA = 2f;        // Por ataque
    [SerializeField]
    private float hungerRestore = 30f;
    [SerializeField]
    private float hungerDamage = 5f;
    [SerializeField]
    private float hungerDamageCD = 2f;
    [SerializeField]
    private HungerBar hungerBar;
    private float starvationtimer;

    [Header("UI Stats")]
    [SerializeField] private HealthBar healthBar;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;
    private WeaponController weapon;
    private LevelManager levelManager;
    public bool knockback;
    private InventarioUI inventario;

    private Camera mainCamera;
    private float targetAngle;
    private float currentAngle;
    private bool pendingAttack;

    [SerializeField] private GameObject canvasPause;
    [SerializeField] private GameObject canvasSettings;
    private bool isPaused = false;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetCurrentCharacter(isPlayer2);
        }

        if (GameManager.Instance != null)
        {
            baseDamage += GameManager.Instance.ExtraDamage;
            maxLife += GameManager.Instance.ExtraMaxLife;
        }
        damage = baseDamage;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        levelManager = FindObjectOfType<LevelManager>();
        weapon = GetComponentInChildren<WeaponController>();
        inventario = FindObjectOfType<InventarioUI>();
        mainCamera = Camera.main;
        foreach (Canvas c in FindObjectsByType(typeof(Canvas), FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (c.name == "CanvasPause") canvasPause = c.gameObject;
            if (c.name == "CanvasSettings") canvasSettings = c.gameObject;
        }

        canvasPause.SetActive(false);
        canvasSettings.SetActive(false);

        LoadStats();
        UpdateLife();
        hungerBar.UpdateBar(currentHunger, maxHunger);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
        if (isPaused) return;

        if (isDead == true)
        {
            return;
        }

        if (currentLife <= 0)
        {
            return;
        }


        // Movimiento
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        bool lados = movement.x != 0;
        bool arriba = movement.x == 0 && movement.y > 0;
        bool abajo = movement.x == 0 && movement.y < 0;

        animator.SetBool("Run", lados);
        animator.SetBool("RunUp", arriba);
        animator.SetBool("RunDown", abajo);

        // Flip para los lados
        Face(movement.x);

        if (movement != Vector2.zero)
        {
            targetAngle = GetAngle(movement);
        }

        // Q = curarse
        if (Input.GetKeyDown(KeyCode.Q))
        {
            UsePotion();
        }

        // E = comer                                     
        if (Input.GetKeyDown(KeyCode.F))
        {
            Eat();
        }

        if (Input.GetKeyDown(KeyCode.K)) 
        {
            Cheat();
        }

        // Hambre
        if (GameManager.Instance != null && GameManager.Instance.ExpeditionActive)
        {
            ActualizarHunger();
        }
        else
        {
            starvationtimer = 0f;
        }
    }

    private void LateUpdate()
    {
        if (isDead == true || currentLife <= 0)
        {
            return;
        }

        if (canAttack == false)
        {
            return;
        }

        Attack();
        RotateWeapon();
    }

    private void FixedUpdate()
    {
        if (knockback == true)
        {
            return;
        }

        rb.linearVelocity = movement.normalized * speed;
    }
    private void Pausar()
    {
        isPaused = true;
        Time.timeScale = 0f;
        canvasPause.SetActive(true);

        if (levelManager != null)
        {
            levelManager.ActualizarStats();    
        }
    }

    public void Reanudar()
    {
        isPaused = false;
        Time.timeScale = 1f;
        canvasPause.SetActive(false);
        canvasSettings.SetActive(false);
    }

    public void AbrirOpciones()
    {
        canvasPause.SetActive(false);
        canvasSettings.SetActive(true);
    }
    public void CerrarOpciones()
    {
        canvasPause.SetActive(true);
        canvasSettings.SetActive(false);
    }
    public void SalirAlMenu()
    {
        Time.timeScale = 1f;
        GameManager.Instance.ResetRun();
        SceneManager.LoadScene("MainMenu");
    }

    private void Cheat()
    {
        foreach(TipoRecurso tipo in Enum.GetValues(typeof(TipoRecurso)))
        {
            levelManager.AddItem(tipo, 100);
        }
        currentLife = maxLife;
        UpdateLife();

        currentHunger = maxHunger;
        starvationtimer = 0f;
        hungerBar.UpdateBar(currentHunger, maxHunger);
    }

    // ATAQUE //

    private void Attack()
    {
        if (currentLife <= 0)
        {
            return;
        }

        if (Input.GetMouseButtonDown(1) && pendingAttack == false)
        {
            //AudioManager.Instance.PlaySFX(attackSound);

            if (movement != Vector2.zero)
            {
                weapon.Attack();
            }
            else
            {
                Vector2 clickDirection = GetClickDirection();
                targetAngle = GetAngle(clickDirection);
                Face(clickDirection.x);
                pendingAttack = true;
            }
        }
    }

    // ARMA //

    private void RotateWeapon()
    {
        currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, turnSpeed * Time.deltaTime);
        weaponPivot.rotation = Quaternion.Euler(0, 0, currentAngle);

        if (Mathf.Abs(Mathf.DeltaAngle(0, currentAngle)) > 90)
        {
            weaponPivot.localScale = new Vector3(1, -1, 1);
        }
        else
        {
            weaponPivot.localScale = Vector3.one;
        }

        if (pendingAttack == true && Mathf.Abs(Mathf.DeltaAngle(currentAngle, targetAngle)) < 1f)
        {
            weapon.Attack();
            pendingAttack = false;
        }
    }

    private Vector2 GetClickDirection()
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePosition - transform.position;

        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
        {
            return new Vector2(Mathf.Sign(direction.x), 0);
        }
        else
        {
            return new Vector2(0, Mathf.Sign(direction.y));
        }
    }

    // Pasa una direcci�n a grados
    private float GetAngle(Vector2 direction)
    {
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    // Flip del sprite
    private void Face(float x)
    {
        if (x < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else if (x > 0)
        {
            transform.eulerAngles = Vector3.zero;
        }
    }

    // HAMBRE //

    private void ActualizarHunger()
    {
        GastarHunger(hungerPS * Time.deltaTime);

        if (currentHunger > 0)
        {
            starvationtimer = 0f;
            return;
        }

        starvationtimer += Time.deltaTime;

        if (starvationtimer >= hungerDamageCD)
        {
            starvationtimer = 0f;
            TakeDamage(hungerDamage, false);
        }
    }

    private void GastarHunger(float _value)
    {
        currentHunger = Mathf.Max(0f, currentHunger - _value);
        hungerBar.UpdateBar(currentHunger, maxHunger);
    }

    // COMER Y CURARSE //

    private void Eat()
    {
        if (currentHunger >= maxHunger)
        {
            return;
        }

        if (levelManager.ConsumeItem(TipoRecurso.Comida, 1) == false)
        {
            return;
        }

        currentHunger = Mathf.Min(currentHunger + hungerRestore, maxHunger);
        starvationtimer = 0f;
        hungerBar.Eat(currentHunger, maxHunger);
    }

    private void UsePotion()
    {
        if (currentLife >= maxLife)
        {
            return;
        }

        Receta pocion = levelManager.PotionFinder();

        if (pocion == null)
        {
            return;
        }

        levelManager.ItemRemover(pocion);
        currentLife = Mathf.Min(currentLife + pocion.lifeBonus, maxLife);
        UpdateLife();
    }

    // DA�O //

    public void KnockBack(float _knockbackForce, Vector2 _direct)
    {
        if (isDead == true)
        {
            return;
        }

        knockback = true;
        rb.AddForce(_direct * _knockbackForce);
        Invoke("KnockbackEnd", 0.5f);
    }

    private void KnockbackEnd()
    {
        knockback = false;
    }

    public void TakeDamage(float damageTaken, bool usarArmadura = true)      
    {
        if (isDead == true)
        {
            return;
        }

        if (usarArmadura == true && GameManager.Instance != null && GameManager.Instance.ArmaduraActual != null)
        {
            float reduccion = GameManager.Instance.ArmaduraActual.armorBonus;   
            damageTaken = damageTaken * (1f - reduccion / 100f);        
        }

        currentLife -= damageTaken;
        UpdateLife();

        if (currentLife <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Hit");
        }
    }

    private void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        //AudioManager.Instance.PlaySFX(deathSFX);
        animator.SetTrigger("Death");

        enabled = false;

        if (levelManager != null)
        {
            levelManager.HandlePlayerDeath();
        }
        else
        {
            Debug.LogWarning("PlayerController: No s'ha trobat LevelManager en morir!");
        }
    }

    public void UpdateLife()
    {
        if (healthBar != null)
        {
            healthBar.UpdateBar(currentLife, maxLife);
        }

        if (vidaText == null)
        {
            GameObject obj = GameObject.Find("MaxLife");
            if (obj != null)
            {
                vidaText = obj.GetComponentInChildren<Text>(true);
            }
        }

        if (vidaText != null)
        {
            vidaText.text = currentLife + "/" + maxLife;
        }
    }

    // ZONA DE CRAFTEO //

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Crafteo") && inventario != null)
        {
            inventario.EntrarZonaCrafteo();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Crafteo") && inventario != null)
        {
            inventario.SalirZonaCrafteo();
        }
    }

    private void LoadStats()
    {
        if (GameManager.Instance == null || GameManager.Instance.HasPlayerStats == false)
        {
            return;     
        }

        if (GameManager.Instance.PlayerLife <= 0)
        {
            currentLife = maxLife;
            currentHunger = maxHunger;
            return;
        }

        currentLife = Mathf.Min(GameManager.Instance.PlayerLife, maxLife);
        currentHunger = GameManager.Instance.PlayerHunger;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SavePlayerStats(currentLife, currentHunger);
        }
    }
}