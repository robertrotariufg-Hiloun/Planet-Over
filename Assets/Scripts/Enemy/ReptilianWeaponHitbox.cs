
using System.Collections.Generic;
using UnityEngine;

public class ReptilianWeaponHitbox : MonoBehaviour
{
    [Header("Dany")]
    [SerializeField] private float damage = 10f;

    private Collider2D weaponCollider;
    private HashSet<PlayerController> hitPlayers = new HashSet<PlayerController>();

    private void Awake()
    {
        weaponCollider = GetComponent<Collider2D>();
        weaponCollider.isTrigger = true;
        weaponCollider.enabled = false;
    }

    // Activa el cop i prepara una nova detecció
    public void BeginAttack()
    {
        hitPlayers.Clear();
        weaponCollider.enabled = true;
    }

    public void EndAttack()
    {
        weaponCollider.enabled = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!weaponCollider.enabled)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null || hitPlayers.Contains(player))
            return;

        hitPlayers.Add(player);
        player.TakeDamage(damage);
    }
}
