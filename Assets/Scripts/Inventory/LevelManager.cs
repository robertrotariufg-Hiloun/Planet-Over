
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public GameData gameData;

    [Header("Temps")]
    [SerializeField]
    private float dayDuration = 300f;

    [SerializeField]
    private int startHour;

    [SerializeField]
    private int endHour;

    [Header("Interfície")]
    [SerializeField]
    private TMP_Text clockText;

    [SerializeField]
    private GameObject endDayPanel;

    [SerializeField]
    private Button continueButton;

    private float elapsedTime;
    private bool dayEnded;

    [Header("Inventario (esquina)")]
    public Text[] textos;
    public GameObject[] imageInventory;

    [Header("Notificacions de recursos")]
    [SerializeField] private GameObject notificationPrefab;
    [SerializeField] private Transform notificationContainer;

    [Header("UI")]
    [SerializeField]
    private GameObject panelPausa;

    [SerializeField]
    [FormerlySerializedAs("espadaText")]
    private Text armaText;

    [SerializeField]
    private Text armaduraText;

    [SerializeField]
    private GameObject panelLoading;

    [SerializeField]
    private Animator loading;

    [Header("Crafteos")]
    public List<Receta> todosObjetos;

    [Header("Niveles (última mejora crafteada)")]
    public Receta armaActual;
    public Receta armaduraActual;

    [SerializeField] private AudioClip musica;

    void Start()
    {
        elapsedTime = 0f;
        dayEnded = false;

        if (endDayPanel != null)
            endDayPanel.SetActive(false);

        if (continueButton != null)
            continueButton.onClick.AddListener(ContinueToShip);

        UpdateClock();

        Debug.Log("Dia iniciat. Hora: 08:00");

        //AudioManager.Instance.PlayMusic(musica);
        UpdateUI();
        ActualizarStats();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Pause();

        if (dayEnded)
            return;

        elapsedTime += Time.deltaTime;

        UpdateClock();

        if (elapsedTime >= dayDuration)
            EndDay();
    }

    public void Pause()
    {
        if (panelPausa.activeInHierarchy == false)
        {
            ActualizarStats();
            //AudioManager.Instance.FadeOutMusic(1.5f);
            panelPausa.SetActive(true);
            Time.timeScale = 0;
        }
        else
        {
            //AudioManager.Instance.SetMusicVolume(0.4f);
            panelPausa.SetActive(false);
            Time.timeScale = 1;
        }
    }

    public void PlayButton()
    {
        panelLoading.SetActive(true);
        loading.SetBool("Load", true);
        StartCoroutine(Loading());
    }

    private IEnumerator Loading()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(1);
        yield return new WaitForSeconds(1f);
        panelLoading.SetActive(false);
    }

    public void MainMenuButton()
    {
        //AudioManager.instance.StopMusic();
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ActualizarStats()
    {
        if (armaText == null || armaduraText == null)
        {
            Debug.LogWarning("LevelManager: falten armaText o armaduraText en l'inspector");
            return;
        }

        armaText.text = TextoNivel(armaActual);
        armaduraText.text = TextoNivel(armaduraActual);
    }

    private string TextoNivel(Receta actual)
    {
        if (actual == null)
            return "LVL 0";

        if (actual.siguienteNivel == null)
            return "MAX LVL";

        return actual.LVL;
    }

    // Suma recursos i mostra la notificació
    public void AddItem(TipoRecurso tipo, int amount)
    {
        Debug.Log("LEVEL MANAGER: AddItem executat! Recurs: " + tipo);

        bool found = false;

        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            if (gameData.recursos[i].tipo == tipo)
            {
                gameData.recursos[i].cantidad =
                    Mathf.Max(0, gameData.recursos[i].cantidad + amount);

                found = true;
                Debug.Log("LEVEL MANAGER: Recurs afegit correctament.");
                break;
            }
        }

        if (!found)
        {
            Debug.LogWarning("No s'ha trobat el recurs: " + tipo);
            return;
        }

        UpdateUI();

        Debug.Log("LEVEL MANAGER: Cridant ShowPickupNotification...");
        ShowPickupNotification(tipo, amount);
    }

    // Crea la notificació amb la icona i el nom del recurs
    private void ShowPickupNotification(TipoRecurso tipo, int amount)
    {
        Debug.Log("NOTIFICACIÓ: Entrant al mètode");

        if (notificationPrefab == null)
        {
            Debug.LogError("NOTIFICACIÓ: Prefab NULL!");
            return;
        }

        if (notificationContainer == null)
        {
            Debug.LogError("NOTIFICACIÓ: Container NULL!");
            return;
        }

        Debug.Log("NOTIFICACIÓ: Creant prefab...");

        GameObject notification = Instantiate(notificationPrefab, notificationContainer);

        Debug.Log("NOTIFICACIÓ: Prefab creat: " + notification.name);

        PickupNotificationItem item = notification.GetComponent<PickupNotificationItem>();

        if (item == null)
        {
            Debug.LogError("NOTIFICACIÓ: El prefab no té PickupNotificationItem al mateix objecte arrel!");
            return;
        }

        foreach (Recursos recurso in gameData.recursos)
        {
            if (recurso.tipo == tipo)
            {
                item.Setup(recurso.imageObj, "x" + amount + " " + GetResourceName(tipo));
                Debug.Log("NOTIFICACIÓ: Setup executat correctament");
                return;
            }
        }

        Debug.LogError("NOTIFICACIÓ: No s'ha trobat el recurs a GameData");
    }

    // Nom visual dels recursos
    private string GetResourceName(TipoRecurso tipo)
    {
        switch (tipo)
        {
            case TipoRecurso.PlantaRoja:
                return "Planta roja";

            case TipoRecurso.FragmentoMetal:
                return "Fragment de metall";

            case TipoRecurso.Piedra:
                return "Pedra";

            case TipoRecurso.PlantaAzul:
                return "Planta blava";

            case TipoRecurso.Fluorita:
                return "Fluorita";

            case TipoRecurso.Mineral:
                return "Mineral";

            case TipoRecurso.Comida:
                return "Carn";

            default:
                return tipo.ToString();
        }
    }

    public int GetCantidad(TipoRecurso tipo)
    {
        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            if (gameData.recursos[i].tipo == tipo)
                return gameData.recursos[i].cantidad;
        }

        return 0;
    }

    public void AddItemInventario(int itemIndex)
    {
        gameData.inventarioUsuario.Add(todosObjetos[itemIndex]);
    }

    public void UpdateUI()
    {
        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            if (i >= imageInventory.Length || i >= textos.Length)
                break;

            if (gameData.recursos[i].cantidad <= 0)
            {
                imageInventory[i].SetActive(false);
                textos[i].gameObject.SetActive(false);
            }
            else
            {
                imageInventory[i].SetActive(true);
                imageInventory[i].GetComponent<Image>().sprite =
                    gameData.recursos[i].imageObj;

                textos[i].gameObject.SetActive(true);
                textos[i].text =
                    "x" + gameData.recursos[i].cantidad.ToString();
            }
        }
    }

    // Actualitza el rellotge digital
    private void UpdateClock()
    {
        float progress = Mathf.Clamp01(elapsedTime / dayDuration);
        float totalGameMinutes = (endHour - startHour) * 60f * progress;

        int currentHour = startHour + Mathf.FloorToInt(totalGameMinutes / 60f);
        int currentMinute = Mathf.FloorToInt(totalGameMinutes % 60f);

        if (clockText != null)
        {
            clockText.text =
                currentHour.ToString("00") + ":" +
                currentMinute.ToString("00");
        }
    }

    // Finalitza el dia
    private void EndDay()
    {
        dayEnded = true;
        elapsedTime = dayDuration;

        UpdateClock();

        endDayPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Dia finalitzat! Hora: 23:00");
        Debug.Log("Esperant que el jugador continuï cap a Nave.");
    }

    // Carrega la nau quan premem el botó
    public void ContinueToShip()
    {
        Debug.Log("Carregant escena Nave...");
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nave");
    }


    public string GetTimeString()
    {
        float progress = Mathf.Clamp01(elapsedTime / dayDuration);

        float totalMinutes = (endHour - startHour) * 60f * progress;

        int currentHour = startHour + Mathf.FloorToInt(totalMinutes / 60f);
        int currentMinute = Mathf.FloorToInt(totalMinutes % 60f);

        return currentHour.ToString("00") + ":" +
               currentMinute.ToString("00");
    }

    public float GetTimeNormalized()
    {
        return Mathf.Clamp01(elapsedTime / dayDuration);
    }

}
