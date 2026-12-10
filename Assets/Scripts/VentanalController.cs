
using UnityEngine;
using UnityEngine.InputSystem;

public class VentanalController : MonoBehaviour
{
    [Header("Configuració")]
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private string sceneToLoad;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private bool isEscapePoint = false;

    private bool playerInside;
    private bool interactionUsed;
    private LevelManager levelManager;

    private void Start()
    {
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        levelManager = FindObjectOfType<LevelManager>();
    }

    private void Update()
    {
        if (!playerInside || interactionUsed)
            return;

        if (levelManager.expeditionDone) return;

        if (Input.GetKeyDown(interactKey))
        {
            if (isEscapePoint)
            {
                if (levelManager == null)
                    levelManager = FindObjectOfType<LevelManager>();

                if (levelManager != null)
                {
                    interactionUsed = true;

                  //  Debug.Log("ESCAPADA: Jugador ha arribat a la nau!");

                    levelManager.HandleSuccessfulEscape();
                }
                else
                {
                 //   Debug.LogError("No s'ha trobat LevelManager!");
                }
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
        if (levelManager.expeditionDone)
            return;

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
