using UnityEngine;

public class ObjetoInteractuable : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private VisorObjeto visor;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private bool playerInside;

    private void Start()
    {
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        if (visor != null && visor.panel != null)
            visor.panel.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside || visor == null)
            return;

        if (visor.estaAbierto)
        {
            if (promptCanvas != null)
                promptCanvas.SetActive(false);

            return;
        }

        if (Time.frameCount <= visor.frameCierre)
            return;

        if (promptCanvas != null && !promptCanvas.activeSelf)
            promptCanvas.SetActive(true);

        if (Input.GetKeyDown(interactKey))
            visor.Abrir();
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
        if (other.CompareTag("Player"))
        {
            playerInside = false;

            if (promptCanvas != null)
                promptCanvas.SetActive(false);
        }
    }
}