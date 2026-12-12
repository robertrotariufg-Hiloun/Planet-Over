using UnityEngine;

public class BedNextDay : MonoBehaviour
{
    [Header("Configuració")]
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private string sceneToLoad;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Recuperació en dormir")]
    [SerializeField] private float lifeRecovery = 10f;

    private bool playerInside;
    private bool interactionUsed;

    private void Start()
    {
        if (promptCanvas != null)
            promptCanvas.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside || interactionUsed ||
            !Input.GetKeyDown(interactKey))
            return;

        GameManager manager = GameManager.Instance;

        if (manager == null)
        {
            Debug.LogError("BedNextDay: no existeix GameManager.");
            return;
        }

        PlayerController player = FindObjectOfType<PlayerController>();

        if (player != null && !player.isDead)
        {
            player.currentLife = Mathf.Min(
                player.currentLife + lifeRecovery,
                player.maxLife
            );

            player.UpdateLife();
            Debug.Log("Has recuperat " + lifeRecovery + " punts de vida dormint.");
        }
        else
        {
            Debug.LogWarning("BedNextDay: no s'ha trobat cap jugador viu per recuperar vida.");
        }

        interactionUsed = true;
        manager.SleepNextDay();

        if (!string.IsNullOrEmpty(sceneToLoad))
            SceneFader.LoadScene(sceneToLoad);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerInside = true;

        if (promptCanvas != null)
            promptCanvas.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;
        interactionUsed = false;

        if (promptCanvas != null)
            promptCanvas.SetActive(false);
    }
}
