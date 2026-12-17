using UnityEngine;

public class MineralController : MonoBehaviour
{
    [Header("VIDA")]
    [SerializeField] private float hits = 3f;

    [Header("DROP")]
    [SerializeField] private GameObject dropM;
    [SerializeField] private TipoRecurso dropResource;

    [SerializeField, Range(0, 100)] private float secondDropChance = 40f;
    [SerializeField, Range(0, 100)] private float thirdDropChance = 20f;
    [SerializeField] private float spreadRadius = 0.8f;

    [Header("EFECTO")]
    [SerializeField] private GameObject breakEffect;

    private bool isBroken;

    public void TakeDamage(float damage)
    {
        if (isBroken == true)
        {
            return;
        }

        hits -= damage;

        if (hits <= 0)
        {
            isBroken = true;
            DropResource();
            SpawnBreakEffect();
            Destroy(gameObject);
        }
    }

    // DROP //

    private void DropResource()
    {
        if (dropM == null)
        {
            return;
        }

        // Mínimo 1 siempre
        int amount = 1;

        // Posibilidad de 2
        if (Random.Range(0f, 100f) < secondDropChance)
        {
            amount = 2;

            // Posibilidad de 3 (solo si ha salido el 2º)
            if (Random.Range(0f, 100f) < thirdDropChance)
            {
                amount = 3;
            }
        }

        for (int i = 0; i < amount; i++)
        {
            SpawnDrop();
        }

        Debug.Log("DROP GENERAT: " + dropResource + " x" + amount);
    }

    private void SpawnDrop()
    {
        // Punto donde caerá el drop
        Vector2 destino = (Vector2)transform.position + Random.insideUnitCircle * spreadRadius;

        GameObject drop = Instantiate(dropM, transform.position, Quaternion.identity);
        ResourceDrop resource = drop.GetComponent<ResourceDrop>();

        if (resource == null)
        {
            drop.transform.position = destino;
            return;
        }

        resource.SetResourceType(dropResource);

        // El drop sale disparado desde el mineral y no se puede recoger hasta que aterriza
        resource.Launch(destino);
    }

    // EFECTO //

    private void SpawnBreakEffect()
    {
        if (breakEffect == null)
        {
            return;
        }

        Instantiate(breakEffect, transform.position, Quaternion.identity);
    }
}
