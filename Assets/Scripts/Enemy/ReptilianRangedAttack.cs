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

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoDisparo;
    [SerializeField] private AudioClip sonidoLanza;

    private float nextAttackTime;
    private bool isAttacking;

    public float AttackRange => attackRange;
    public float MinimumRange => minimumRange;

    public void TryAttack(Vector2 direction)
    {
        if (isAttacking || Time.time < nextAttackTime)
            return;

        StartCoroutine(ThrowRoutine(direction));
    }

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

        GameObject spear = Instantiate(
            spearPrefab,
            firePoint.position,
            Quaternion.identity
        );

        SonidoMundo.Sonar(sonidoDisparo, firePoint.position);
        SonidoMundo.Sonar(sonidoLanza, firePoint.position, 0.7f);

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