using UnityEngine;

public class BedNextDay : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private float lifeRecovery = 10f;

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoDormir;

    private GameObject canvasInteract;
    private PlayerController player;
    private bool playerInside;
    private bool slept;

    private void Start()
    {
        canvasInteract = GameObject.Find("InteractableObjects/Bed/CanvasInteract");
        canvasInteract.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside || slept || !PuedeDormir() || !Input.GetKeyDown(interactKey))
            return;

        slept = true;
        canvasInteract.SetActive(false);
        Sonar(sonidoDormir);

        player.currentLife = Mathf.Min(player.currentLife + lifeRecovery, player.maxLife);
        player.UpdateLife();

        GameManager.Instance.SleepNextDay();

        if (!string.IsNullOrEmpty(sceneToLoad))
            SceneFader.LoadScene(sceneToLoad);
    }

    private bool PuedeDormir()
    {
        return GameManager.Instance.ExpeditionDone;
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        player = collision.GetComponentInParent<PlayerController>();
        playerInside = true;
        canvasInteract.SetActive(!slept && PuedeDormir());
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerInside = false;
        canvasInteract.SetActive(false);
    }
}