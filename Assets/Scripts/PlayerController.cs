
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField]
    private float speed;

    [Header("Vida")]
    public float maxLife;
    public float currentLife;
    public bool isDead = false;
    [SerializeField] 
    private Text vidaText;

    [Header("Ataque")]
    public float baseDamage;
    public float damage;
    public float damage_2 = 1f;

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

    private void Start()
    {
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

        UpdateLife();
        hungerBar.UpdateBar(currentHunger, maxHunger);
    }

    private void Update()
    {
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
        if (movement.x < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else if (movement.x > 0)
        {
            transform.eulerAngles = Vector3.zero;
        }

        Attack();

        // Q = curarse
        if (Input.GetKeyDown(KeyCode.Q))
        {
            UsePotion();
        }

        // E = comer                                     
        if (Input.GetKeyDown(KeyCode.E))
        {
            Eat();
        }

        // Hambre
        if (GameManager.Instance != null && GameManager.Instance.ExpeditionActive)
        {
            ActualizarHunger();
        }
        else
        {
            currentHunger = maxHunger;
            starvationtimer = 0f;
            hungerBar.UpdateBar(currentHunger, maxHunger);
        }
    }

    private void FixedUpdate()
    {
        if (knockback == true)
        {
            return;
        }

        rb.linearVelocity = movement.normalized * speed;
    }

    // ATAQUE //

    private void Attack()
    {
        if (currentLife <= 0)
        {
            return;
        }

        if (Input.GetMouseButtonDown(1))
        {
            //AudioManager.Instance.PlaySFX(attackSound);
            weapon.Attack();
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
            TakeDamage(hungerDamage);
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

    // DAÑO //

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

    public void TakeDamage(float damageTaken)
    {
        if (isDead == true)
        {
            return;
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
}
