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

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoAtaque;

    private float nextAttackTime;
    private bool isAttacking;

    private Vector3 originalWeaponPosition;
    private Vector3 originalPivotPosition;
    private Vector3 originalPivotScale;
    private Quaternion originalPivotRotation;

    private Quaternion directionRotation;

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
        originalPivotRotation = weaponPivot.localRotation;
    }

    public void SetWeaponSide(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.01f)
            direction = Vector2.right;

        direction.Normalize();

        float offsetX = Mathf.Abs(originalPivotPosition.x);
        float offsetY = Mathf.Abs(originalPivotPosition.y);

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0)
            {
                weaponPivot.localPosition = new Vector3(
                    offsetX,
                    originalPivotPosition.y,
                    originalPivotPosition.z
                );

                weaponPivot.localScale = originalPivotScale;
                directionRotation = Quaternion.identity;
            }
            else
            {
                weaponPivot.localPosition = new Vector3(
                    -offsetX,
                    originalPivotPosition.y,
                    originalPivotPosition.z
                );

                weaponPivot.localScale = new Vector3(
                    -Mathf.Abs(originalPivotScale.x),
                    originalPivotScale.y,
                    originalPivotScale.z
                );

                directionRotation = Quaternion.identity;
            }
        }
        else if (direction.y > 0)
        {
            weaponPivot.localPosition = new Vector3(
                0f,
                offsetY,
                originalPivotPosition.z
            );

            weaponPivot.localScale = originalPivotScale;
            directionRotation = Quaternion.Euler(0f, 0f, 90f);
        }
        else
        {
            weaponPivot.localPosition = new Vector3(
                0f,
                -offsetY,
                originalPivotPosition.z
            );

            weaponPivot.localScale = originalPivotScale;
            directionRotation = Quaternion.Euler(0f, 0f, -90f);
        }

        weaponPivot.localRotation = directionRotation;
    }

    public void TryAttack(Vector2 direction)
    {
        if (isAttacking || Time.time < nextAttackTime)
            return;

        SetWeaponSide(direction);

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + cooldown;

        SonidoMundo.Sonar(sonidoAtaque, transform.position);

        float timer = 0f;
        bool hitboxActive = false;

        while (timer < attackDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / attackDuration);

            float movement = progress < 0.5f
                ? progress * 2f
                : (1f - progress) * 2f;

            if (attackType == AttackType.Swing)
            {
                float rotationDirection = weaponPivot.localScale.x < 0 ? 1f : -1f;

                float angle = Mathf.Lerp(
                    0f,
                    swingAngle * rotationDirection,
                    movement
                );

                weaponPivot.localRotation = directionRotation *
                    Quaternion.Euler(0f, 0f, angle);
            }
            else
            {
                float rotationDirection = weaponPivot.localScale.x < 0 ? 1f : -1f;

                float angle = Mathf.Lerp(
                    0f,
                    thrustPivotAngle * rotationDirection,
                    movement
                );

                weaponPivot.localRotation = directionRotation *
                    Quaternion.Euler(0f, 0f, angle);
            }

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

        weaponPivot.localRotation = directionRotation;
        weapon.localPosition = originalWeaponPosition;

        isAttacking = false;
    }
}