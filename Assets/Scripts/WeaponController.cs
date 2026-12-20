using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Atac")]
    [SerializeField] private float knockBackForce;

    [Header("Sonidos")]
    [SerializeField] private AudioClip[] sonidosGolpeEnemigo;

    private Animator animator;
    private LevelManager levelManager;
    private PlayerController player;

    private HashSet<ReptilianEnemy> enemiesHit = new HashSet<ReptilianEnemy>();
    private HashSet<MineralController> mineralsHit = new HashSet<MineralController>();
    private HashSet<EnemyBase> enemyBaseHit = new HashSet<EnemyBase>();

    private void Start()
    {
        animator = GetComponent<Animator>();
        levelManager = FindObjectOfType<LevelManager>();
        player = GetComponentInParent<PlayerController>();

    }

    public void Attack()
    {
        enemiesHit.Clear();
        mineralsHit.Clear();
        enemyBaseHit.Clear();

        if (animator != null)
            animator.SetTrigger("Attack");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        DetectEnemy(collision);
        DetectEnemyBase(collision);
        DetectMineral(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        DetectEnemy(collision);
        DetectEnemyBase(collision);
        DetectMineral(collision);
    }

    private void DetectEnemy(Collider2D collision)
    {
        if (player == null)
            return;

        ReptilianEnemy reptilian =
            collision.GetComponentInParent<ReptilianEnemy>();

        if (reptilian == null)
            return;

        if (enemiesHit.Contains(reptilian))
            return;

        enemiesHit.Add(reptilian);
        SonidoMundo.SonarAleatorio(sonidosGolpeEnemigo, reptilian.transform.position);

        Debug.Log("PLAYER: Atacant reptilià! Dany: " + player.damage);

        reptilian.TakeDamage(player.damage);

        Vector2 knockbackDirection =
            (reptilian.transform.position - transform.position).normalized;

        reptilian.KnockBack(knockBackForce, knockbackDirection);
    }

    private void DetectEnemyBase(Collider2D collision)
    {
        if (player == null)
        {
            return;
        }

        if (collision.isTrigger)
        {
            return;
        }

        EnemyBase enemy = collision.GetComponentInParent<EnemyBase>();

        if (enemy == null)
        {
            return;
        }

        if (enemyBaseHit.Contains(enemy))
        {
            return;
        }

        enemyBaseHit.Add(enemy);
        SonidoMundo.SonarAleatorio(sonidosGolpeEnemigo, enemy.transform.position);
        enemy.TakeDamage(player.damage);

        Vector2 knockbackDirection =
            (enemy.transform.position - transform.position).normalized;

        enemy.KnockBack(knockBackForce, knockbackDirection);
    }

    private void DetectMineral(Collider2D collision)
    {
        if (player == null)
            return;

        MineralController mineral =
            collision.GetComponentInParent<MineralController>();

        if (mineral == null)
            return;

        if (mineralsHit.Contains(mineral))
            return;

        mineralsHit.Add(mineral);

        Debug.Log("PLAYER: Picant mineral! Dany: " + player.damage);

        mineral.TakeDamage(player.damage_2);
    }
}