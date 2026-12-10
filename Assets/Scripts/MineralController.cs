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
    [SerializeField] private float spreadRadius = 0.4f;

    public void TakeDamage(float damage)
    {
        hits -= damage;

        if (hits <= 0)
        {
            DropResource();
            Destroy(gameObject);
        }
    }

    private void DropResource()
    {
        if (dropM == null) return;

        // Mínim 1 sempre
        int amount = 1;

        // Possibilitat de 2
        if (Random.Range(0f, 100f) < secondDropChance)
        {
            amount = 2;

            // Possibilitat de 3 (només si ha sortit el 2n)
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
        Vector2 offset = Random.insideUnitCircle * spreadRadius;
        Vector3 pos = transform.position + (Vector3)offset;

        GameObject drop = Instantiate(dropM, pos, Quaternion.identity);

        ResourceDrop resource = drop.GetComponent<ResourceDrop>();

        if (resource != null)
        {
            resource.SetResourceType(dropResource);
        }
    }
}