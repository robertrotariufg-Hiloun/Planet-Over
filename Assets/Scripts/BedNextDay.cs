
using UnityEngine;

public class BedNextDay : MonoBehaviour
{
    [Header("Configuració")]
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private string sceneToLoad;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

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
