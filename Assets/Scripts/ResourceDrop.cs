
using UnityEngine;

public class ResourceDrop : MonoBehaviour
{
    [Header("Recurs")]
    [SerializeField] private TipoRecurso resourceType;
    [SerializeField] private int quanty = 1;
    [SerializeField] private float pickupDelay = 0.5f;
    private float spawnTime;

    private LevelManager levelManager;
    private bool collected;

    public TipoRecurso ResourceType => resourceType;

    //Assigna el recurs des de l'enemic
    public void SetResourceType(TipoRecurso type)
    {
        resourceType = type;
    }

    private void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();

        spawnTime = Time.time;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Evita recollir el recurs immediatament en aparèixer
        if (Time.time < spawnTime + pickupDelay)
            return;

        if (collected)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        if (levelManager == null)
        {
            Debug.LogError("No s'ha trobat el LevelManager!");
            return;
        }

        collected = true;
        levelManager.AddItem(resourceType, quanty);

        Debug.Log("RECURS RECOLLIT: " + resourceType + " x" + quanty);

        Destroy(gameObject);
    }
}

