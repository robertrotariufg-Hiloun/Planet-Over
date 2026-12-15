using UnityEngine;

public class SpearProjectile : MonoBehaviour
{
    [Header("Dany")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Obstacles")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float destroyDelay = 2f;

    private Rigidbody2D rb;
    private Collider2D projectileCollider;
    private bool hasCollided;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        projectileCollider = GetComponent<Collider2D>();
    }

    // Dona velocitat a la llança
    public void Launch(Vector2 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;

        Destroy(gameObject, destroyDelay);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasCollided)
            return;

        int otherLayer = 1 << other.gameObject.layer;

        // Col·lisió amb el jugador
        if ((playerLayer.value & otherLayer) != 0)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();

            if (player != null)
            {
                hasCollided = true;
                player.TakeDamage(damage);
                Destroy(gameObject);
            }

            return;
        }

        // Col·lisió amb un obstacle
        if ((obstacleLayer.value & otherLayer) != 0)
        {
            hasCollided = true;

            rb.linearVelocity = Vector2.zero;
            projectileCollider.enabled = false;

            Destroy(gameObject, destroyDelay);
        }
    }
}

