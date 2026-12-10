using UnityEngine;

public class BedNextDay : MonoBehaviour
{
    [Header("Configuració")]
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private string sceneToLoad;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private bool playerInside;
    private bool interactionUsed;
    private LevelManager levelManager;

    private void Update()
    {
        if (!playerInside || interactionUsed)
            return;

        if (Input.GetKeyDown(interactKey))
        {

                if (levelManager == null)
                    levelManager = FindObjectOfType<LevelManager>();

                if (levelManager != null)
                {
                    interactionUsed = true;

                    //  Debug.Log("ESCAPADA: Jugador ha arribat a la nau!");

                }

            else
            {
                interactionUsed = true;
                SceneFader.LoadScene(sceneToLoad);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = true;

            if (promptCanvas != null)
                promptCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            interactionUsed = false;

            if (promptCanvas != null)
                promptCanvas.SetActive(false);
        }
    }
}
