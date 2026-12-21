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
    private bool esVentanaFinal = false;

    [Header("Sonidos")]
    [SerializeField]
    private AudioClip sonidoSalir;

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

        if (TienePropulsores() == true)
        {
            if (esVentanaFinal == true && Input.GetKeyDown(interactKey))
            {
                interactionUsed = true;
                Sonar(sonidoSalir);
                SceneFader.LoadScene("TransSelvara");
            }
            return;
        }

        if (disableAfterExpedition && GameManager.Instance != null &&
            GameManager.Instance.ExpeditionDone)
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
                    Sonar(sonidoSalir);
                    levelManager.HandleSuccessfulEscape();
                }
                else
                {
                    Debug.LogError("No s'ha trobat LevelManager!");
                }
            }
            else
            {
                if (string.IsNullOrEmpty(sceneToLoad))
                {
                    Debug.LogWarning(name + ": falta indicar l'escena de destí.", this);
                    return;
                }

                interactionUsed = true;
                Sonar(sonidoSalir);
                SceneFader.LoadScene(sceneToLoad);
            }
        }
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }

    private bool TienePropulsores()
    {
        return GameManager.Instance != null && GameManager.Instance.PropulsoresCrafteados;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerInside = true;

        if (TienePropulsores() == true)
        {
            if (promptCanvas != null)
                promptCanvas.SetActive(esVentanaFinal);
            return;
        }

        bool expeditionAlreadyDone =
            GameManager.Instance != null && GameManager.Instance.ExpeditionDone;

        if (disableAfterExpedition && expeditionAlreadyDone)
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