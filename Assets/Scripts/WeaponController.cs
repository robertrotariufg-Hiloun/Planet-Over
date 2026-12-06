using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Atac")]
    [SerializeField] private float knockBackForce;

    private Animator animator;
    private LevelManager levelManager;
    private PlayerController player;

    private HashSet<ReptilianEnemy> enemiesHit = new HashSet<ReptilianEnemy>();

    private void Start()
    {
        animator = GetComponent<Animator>();
        levelManager = FindObjectOfType<LevelManager>();
        player = GetComponentInParent<PlayerController>();

        if (player == null)
            Debug.LogError("WeaponController: No s'ha trobat PlayerController!");

        if (animator == null)
            Debug.LogError("WeaponController: No s'ha trobat Animator!");
    }

    public void Attack()
    {
        // Permet tornar a fer mal en un nou atac
        enemiesHit.Clear();

        if (animator != null)
            animator.SetTrigger("Attack");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        DetectEnemy(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        DetectEnemy(collision);
    }

    private void DetectEnemy(Collider2D collision)
    {
        if (player == null)
            return;

        // Busca l'enemic al mateix objecte o als seus pares
        ReptilianEnemy reptilian =
            collision.GetComponentInParent<ReptilianEnemy>();

        if (reptilian == null)
            return;

        // Evita fer mal més d'una vegada durant el mateix atac
        if (enemiesHit.Contains(reptilian))
            return;

        enemiesHit.Add(reptilian);

        Debug.Log("PLAYER: Atacant reptilià! Dany: " + player.damage);

        reptilian.TakeDamage(player.damage);

        Vector2 knockbackDirection =
            (reptilian.transform.position - transform.position).normalized;

        reptilian.KnockBack(knockBackForce, knockbackDirection);
    }
}
