using UnityEngine;
using UnityEngine.InputSystem;

public class VentanalController : MonoBehaviour
{
    [Header("Configuració")]
    [SerializeField] 
    private GameObject promptCanvas;
    [SerializeField] 
    private string sceneToLoad;
    [SerializeField] 
    private KeyCode interactKey = KeyCode.E;
    [SerializeField] 
    private bool isEscapePoint = false;
    [SerializeField] 
    private bool disableAfterExpedition = false;

    [Header("Propulsores")]                             
    [SerializeField]
    private string sceneWithPropulsores;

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

        // Només bloqueja aquest ventanal si s'ha completat una expedició.
        if (disableAfterExpedition && GameManager.Instance != null &&
            GameManager.Instance.ExpeditionDone && TienePropulsores() == false)
        {
            if (promptCanvas != null)
                promptCanvas.SetActive(false);

            return;
        }

        if (Input.GetKeyDown(interactKey))
        {
            if (isEscapePoint)
            {
                if (levelManager == null)
                    levelManager = FindObjectOfType<LevelManager>();

                if (levelManager != null)
                {
                    interactionUsed = true;
                    levelManager.HandleSuccessfulEscape();
                }
                else
                {
                    Debug.LogError("No s'ha trobat LevelManager!");
                }
            }
            else
            {
                string destino = sceneToLoad;

                if (TienePropulsores() == true)
                {
                    destino = sceneWithPropulsores;
                }

                if (string.IsNullOrEmpty(destino))
                {
                    Debug.LogWarning(name + ": falta indicar l'escena de destí.", this);
                    return;
                }

                interactionUsed = true;
                SceneFader.LoadScene(destino);         
            }
        }
    }

    private bool TienePropulsores()
    {
        return GameManager.Instance != null
            && GameManager.Instance.PropulsoresCrafteados
            && string.IsNullOrEmpty(sceneWithPropulsores) == false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerInside = true;

        bool expeditionAlreadyDone =
            GameManager.Instance != null && GameManager.Instance.ExpeditionDone;

        if (disableAfterExpedition && expeditionAlreadyDone && TienePropulsores() == false)
        {
            if (promptCanvas != null)
                promptCanvas.SetActive(false);
        }
        else
        {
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
