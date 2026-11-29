
using System.Collections;
using UnityEngine;

public class ReptilianRangedAttack : MonoBehaviour
{
    [Header("Atac")]
    [SerializeField] private float attackRange = 4f;
    [SerializeField] private float minimumRange = 3f;
    [SerializeField] private float cooldown = 2f;

    [Header("Projectil")]
    [SerializeField] private GameObject spearPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 7f;
    [SerializeField] private float spriteAngleOffset = -43f;

    [Header("Animació")]
    [SerializeField] private Transform weaponPivot;
    [SerializeField] private float throwAngle = -45f;
    [SerializeField] private float throwDuration = 0.3f;

    private float nextAttackTime;
    private bool isAttacking;

    public float AttackRange => attackRange;
    public float MinimumRange => minimumRange;

    // Comprova si pot llançar
    public void TryAttack(Vector2 direction)
    {
        if (isAttacking || Time.time < nextAttackTime)
            return;

        StartCoroutine(ThrowRoutine(direction));
    }

    // Executa el llançament
    private IEnumerator ThrowRoutine(Vector2 direction)
    {
        isAttacking = true;
        nextAttackTime = Time.time + cooldown;

        Quaternion originalRotation = weaponPivot.localRotation;
        Quaternion targetRotation = Quaternion.Euler(0, 0, throwAngle);

        float timer = 0f;

        while (timer < throwDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / throwDuration);

            weaponPivot.localRotation = Quaternion.Lerp(
                originalRotation,
                targetRotation,
                progress
            );

            yield return null;
        }

        // Genera i orienta la llança
        GameObject spear = Instantiate(
            spearPrefab,
            firePoint.position,
            Quaternion.identity
        );

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        spear.transform.rotation = Quaternion.Euler(
            0,
            0,
            angle + spriteAngleOffset
        );

        SpearProjectile projectile = spear.GetComponent<SpearProjectile>();

        if (projectile != null)
            projectile.Launch(direction, projectileSpeed);

        weaponPivot.localRotation = originalRotation;

        isAttacking = false;
    }
}
