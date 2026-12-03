using UnityEngine;

public class ResourceDrop : MonoBehaviour
{
    [Header("Recurs")]
    [SerializeField] private TipoRecurso resourceType;

    private LevelManager levelManager;
    private bool collected;

    public TipoRecurso ResourceType => resourceType;

    private void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();


    }

    private void OnTriggerEnter2D(Collider2D other)
    {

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

        levelManager.AddItem(resourceType, 1);

        Destroy(gameObject);
    }
}

