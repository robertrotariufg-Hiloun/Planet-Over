using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField]
    private float knockBackForce;

    private Animator animator;
    private LevelManager levelManager;
    private PlayerController player;

    void Start()
    {
        animator = GetComponent<Animator>();
        levelManager = FindObjectOfType<LevelManager>();
        player = GetComponentInParent<PlayerController>();
    }

    public void Attack()
    {
        animator.SetTrigger("Attack");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {


            // Busca l'enemic al mateix objecte o als seus pares
            ReptilianEnemy reptilian = collision.GetComponentInParent<ReptilianEnemy>();

            if (reptilian != null)
            {
                reptilian.TakeDamage(player.damage);
                reptilian.KnockBack(
                    knockBackForce,
                    (reptilian.transform.position - transform.position).normalized
                );
            }
        }
    }

    /*else if (collision.CompareTag("Wood"))
    {
        Destroy(collision.gameObject);
        levelManager.AddItem("Wood", 1);
    }*/
}

