
using System.Collections;
using UnityEngine;

public class ReptilianAttack : MonoBehaviour
{
    public enum AttackType
    {
        Swing,
        Thrust
    }

    [Header("Atac")]
    [SerializeField] private AttackType attackType = AttackType.Swing;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float cooldown = 1.5f;
    [SerializeField] private float attackDuration = 0.4f;

    [Header("Swing")]
    [SerializeField] private float swingAngle = 60f;

    [Header("Thrust")]
    [SerializeField] private float thrustDistance = 0.7f;
    [SerializeField] private float thrustPivotAngle = 50f;

    [Header("Collider")]
    [SerializeField] private float hitboxStart = 0.1f;
    [SerializeField] private float hitboxDuration = 0.15f;

    [Header("Referències")]
    [SerializeField] private Transform weaponPivot;
    [SerializeField] private Transform weapon;
    [SerializeField] private ReptilianWeaponHitbox weaponHitbox;

    private float nextAttackTime;
    private bool isAttacking;

    private Vector3 originalWeaponPosition;
    private Vector3 originalPivotPosition;
    private Vector3 originalPivotScale;

    private float currentDirectionAngle;

    public float AttackRange => attackRange;

    private void Start()
    {
        if (weapon == null || weaponPivot == null)
        {
            Debug.LogError("Falten referències de l'arma a ReptilianAttack!");
            return;
        }

        originalWeaponPosition = weapon.localPosition;
        originalPivotPosition = weaponPivot.localPosition;
        originalPivotScale = weaponPivot.localScale;

        weaponPivot.localRotation = Quaternion.identity;
    }

    // Col·loca l'arma segons la direcció de l'atac
    public void SetWeaponSide(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.01f)
            direction = Vector2.right;

        direction.Normalize();

        currentDirectionAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rota la posició original del pivot per adaptar-la a les quatre direccions
        Quaternion directionRotation = Quaternion.Euler(0f, 0f, currentDirectionAngle);

        weaponPivot.localPosition = directionRotation * originalPivotPosition;
        weaponPivot.localScale = originalPivotScale;
        weaponPivot.localRotation = directionRotation;
    }

    // Comprova si pot atacar
    public void TryAttack(Vector2 direction)
    {
        if (isAttacking || Time.time < nextAttackTime)
            return;

        SetWeaponSide(direction);

        StartCoroutine(AttackRoutine());
    }

    // Executa l'animació de l'atac
    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + cooldown;

        float timer = 0f;
        bool hitboxActive = false;

        // Angle inicial segons la direcció
        float baseAngle = currentDirectionAngle;

        // Angle final del Swing
        float targetAngle = -swingAngle;

        // En Thrust, afegim 50 graus al pivot
        if (attackType == AttackType.Thrust)
        {
            weaponPivot.localRotation = Quaternion.Euler(
                0f,
                0f,
                baseAngle + thrustPivotAngle
            );
        }

        while (timer < attackDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / attackDuration);

            if (attackType == AttackType.Swing)
            {
                float angle;

                if (progress < 0.5f)
                    angle = Mathf.Lerp(0f, targetAngle, progress * 2f);
                else
                    angle = Mathf.Lerp(targetAngle, 0f, (progress - 0.5f) * 2f);

                weaponPivot.localRotation = Quaternion.Euler(
                    0f,
                    0f,
                    baseAngle + angle
                );
            }
            else
            {
                float movement = progress < 0.5f
                    ? progress * 2f
                    : (1f - progress) * 2f;

                weapon.localPosition = originalWeaponPosition +
                    Vector3.right * (thrustDistance * movement);
            }

            // Activa el collider durant el cop
            if (!hitboxActive && timer >= hitboxStart)
            {
                if (weaponHitbox != null)
                    weaponHitbox.BeginAttack();

                hitboxActive = true;
            }

            if (hitboxActive && timer >= hitboxStart + hitboxDuration)
            {
                if (weaponHitbox != null)
                    weaponHitbox.EndAttack();

                hitboxActive = false;
            }

            yield return null;
        }

        if (weaponHitbox != null)
            weaponHitbox.EndAttack();

        // Recupera la posició inicial de l'arma
        weaponPivot.localRotation = Quaternion.Euler(
            0f,
            0f,
            currentDirectionAngle
        );

        weapon.localPosition = originalWeaponPosition;

        isAttacking = false;
    }
}
