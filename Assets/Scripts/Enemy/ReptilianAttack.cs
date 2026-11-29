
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

    private int currentWeaponSide = 1;

    public float AttackRange => attackRange;

    private void Start()
    {
        originalWeaponPosition = weapon.localPosition;
        originalPivotPosition = weaponPivot.localPosition;
        originalPivotScale = weaponPivot.localScale;

        weaponPivot.localRotation = Quaternion.identity;
    }

    // Canvia l'arma de costat segons el jugador
    public void SetWeaponSide(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) < 0.01f)
            return;

        currentWeaponSide = direction.x < 0 ? -1 : 1;

        weaponPivot.localPosition = new Vector3(
            Mathf.Abs(originalPivotPosition.x) * currentWeaponSide,
            originalPivotPosition.y,
            originalPivotPosition.z
        );

        weaponPivot.localScale = new Vector3(
            Mathf.Abs(originalPivotScale.x) * currentWeaponSide,
            originalPivotScale.y,
            originalPivotScale.z
        );
    }

    // Comprova si pot atacar
    public void TryAttack(Vector2 direction)
    {
        SetWeaponSide(direction);

        if (isAttacking || Time.time < nextAttackTime)
            return;

        StartCoroutine(AttackRoutine());
    }

    // Executa l'animació de l'atac
    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + cooldown;

        float timer = 0f;
        bool hitboxActive = false;

        float targetAngle = currentWeaponSide == 1
            ? -swingAngle
            : swingAngle;

        weaponPivot.localRotation = Quaternion.identity;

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

                weaponPivot.localRotation = Quaternion.Euler(0, 0, angle);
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
                weaponHitbox.BeginAttack();
                hitboxActive = true;
            }

            if (hitboxActive && timer >= hitboxStart + hitboxDuration)
            {
                weaponHitbox.EndAttack();
                hitboxActive = false;
            }

            yield return null;
        }

        weaponHitbox.EndAttack();

        weaponPivot.localRotation = Quaternion.identity;
        weapon.localPosition = originalWeaponPosition;

        isAttacking = false;
    }
}
