using UnityEngine;


public class ObjetoInteractuable : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private GameObject promptCanvas;          // el cartelito de "E"
    [SerializeField] private VisorObjeto visor;                // el visor grande (el que tiene la Imagen)
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private bool playerInside;

    private void Start()
    {
        // 1. Empezamos con el cartel y el visor cerrados
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        if (visor != null && visor.panel != null)
            visor.panel.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside || visor == null)
            return;

        // 2. Con el visor abierto no hacemos nada y quitamos el cartel
        if (visor.estaAbierto)
        {
            if (promptCanvas != null)
                promptCanvas.SetActive(false);

            return;
        }

        // 3. Si el visor se acaba de cerrar (con la misma E) no lo volvemos a abrir
        if (Time.frameCount <= visor.frameCierre)
            return;

        // 4. El cartel vuelve a salir si seguimos al lado
        if (promptCanvas != null && !promptCanvas.activeSelf)
            promptCanvas.SetActive(true);

        // 5. Pulsar E abre el visor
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