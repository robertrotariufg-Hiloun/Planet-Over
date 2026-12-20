using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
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
    private int startHour = 8;
    [SerializeField]
    private int endHour = 23;

    [Header("Interfície")]
    [SerializeField]
    private TMP_Text clockText;
    [SerializeField]
    private GameObject endDayPanel;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text expeditionSummaryText;
    [SerializeField] private TMP_Text timeExpiredText;

    [Header("Fade")]
    [SerializeField]
    private Image fadeImage;
    [SerializeField]
    private float redFadeDuration = 1f;
    [SerializeField]
    private float blackFadeDuration = 1f;
    [SerializeField]
    private Color deathColor = new Color(0.6f, 0f, 0f, 1f);

    [Header("Escenes")]
    [SerializeField] private string shipSceneName = "Nave";

    private GameManager gameManager;

    [Header("Inventario (esquina)")]
    public Text[] textos;
    public GameObject[] imageInventory;
    [Header("Consumibles")]
    private Text comidaText;
    private Text curativosText;

    [Header("Notificacions de recursos")]
    [SerializeField]
    private GameObject notificationPrefab;
    [SerializeField]
    private Transform notificationContainer;

    [Header("UI")]
    [SerializeField]
    private GameObject panelPausa;

    private Text armaText;
    private Text armaduraText;

    private Text pausaArmaText;
    private Text pausaArmaduraText;
    private Text pausaVidaText;
    private PlayerController player;

    [SerializeField]
    private GameObject panelLoading;
    [SerializeField]
    private Animator loading;

    [Header("Crafteos")]
    public List<Receta> todosObjetos;

    [Header("Niveles")]
    public Receta armaActual;
    public Receta armaduraActual;
    public bool expeditionDone
    {
        get { return gameManager != null && gameManager.ExpeditionDone; }
    }

    [SerializeField] private AudioClip musica;

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoPausaAbrir;
    [SerializeField] private AudioClip sonidoPausaCerrar;
    [SerializeField] private AudioClip sonidoNotificacion;

    private bool IsShipScene
    {
        get { return SceneManager.GetActiveScene().name == shipSceneName; }
    }

    private void Awake()
    {
        gameManager = GameManager.GetOrCreate(gameData);
        gameData = gameManager.Data;
        gameManager.ConfigureExpeditionTimer(dayDuration);

        gameManager.DebugInventory(
            "ESCENA CARREGADA: " + SceneManager.GetActiveScene().name
        );
    }

    private void Start()
    {
        if (gameManager != null)
        {
            armaActual = gameManager.ArmaActual;
            armaduraActual = gameManager.ArmaduraActual;
        }

        if (fadeImage != null)
        {
            fadeImage.color = Color.clear;
        }

        if (endDayPanel != null)
            endDayPanel.SetActive(false);

        if (timeExpiredText != null)
            timeExpiredText.gameObject.SetActive(gameManager != null && gameManager.IsTimeExpired);

        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(ContinueToShip);
            continueButton.onClick.AddListener(ContinueToShip);
        }

        UpdateClock();
        UpdateUI();
        ActualizarStats();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Pause();

        if (IsShipScene || gameManager == null || !gameManager.ExpeditionActive ||
            gameManager.ExpeditionDone)
            return;

        gameManager.AdvanceTime(Time.deltaTime);
        UpdateClock();

        if (gameManager.IsTimeExpired)
            EndDay();
    }

    public void Pause()
    {
        if (panelPausa == null)
            return;

        if (!panelPausa.activeInHierarchy)
        {
            ActualizarStats();
            panelPausa.SetActive(true);
            Sonar(sonidoPausaAbrir);
            Time.timeScale = 0f;
        }
        else
        {
            panelPausa.SetActive(false);
            Sonar(sonidoPausaCerrar);
            Time.timeScale = 1f;
        }
    }

    public void PlayButton()
    {
        if (panelLoading == null || loading == null)
            return;

        panelLoading.SetActive(true);
        loading.SetBool("Load", true);
        StartCoroutine(Loading());
    }

    private IEnumerator Loading()
    {
        yield return new WaitForSecondsRealtime(3f);
        SceneManager.LoadScene(1);
    }

    public void MainMenuButton()
    {
        if (gameManager != null)
            gameManager.ResetRun();

        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void Reiniciar()
    {
        if (gameManager != null)
            gameManager.ResetRun();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ActualizarStats()
    {
        BuscarTextosStats();

        if (armaText != null)
        {
            armaText.text = TextoNivel(armaActual, "LVL 1");
        }
        else
        {
            Debug.LogWarning("STATS: no encuentro el texto EspadaLVL en esta escena");
        }

        if (armaduraText != null)
        {
            armaduraText.text = TextoNivel(armaduraActual, "LVL 0");
        }
        else
        {
            Debug.LogWarning("STATS: no encuentro el texto ArmaduraLVL en esta escena");
        }

        BuscarTextosPausa();

        if (pausaArmaText != null)
        {
            pausaArmaText.text = TextoNivel(armaActual, "LVL 1");
        }

        if (pausaArmaduraText != null)
        {
            pausaArmaduraText.text = TextoNivel(armaduraActual, "LVL 0");
        }

        if (pausaVidaText != null)
        {
            if (player == null)
            {
                player = FindObjectOfType<PlayerController>();
            }

            if (player != null)
            {
                pausaVidaText.text = player.currentLife + "/" + player.maxLife;
            }
        }
    }

    private string TextoNivel(Receta actual, string textoInicial)
    {
        if (actual == null)
            return textoInicial;

        if (actual.siguienteNivel == null)
            return "MAX LVL";

        return actual.LVL;
    }

    public void AddItem(TipoRecurso tipo, int amount)
    {
        Debug.Log("LEVEL MANAGER: AddItem executat! Recurs: " + tipo);

        if (gameManager == null || gameData == null || gameData.recursos == null)
            return;

        gameManager.AddResource(tipo, amount);
        gameData = gameManager.Data;

        UpdateUI();
        ShowPickupNotification(tipo, amount);
    }

    private void ShowPickupNotification(TipoRecurso tipo, int amount)
    {
        if (notificationPrefab == null || notificationContainer == null)
        {
            Debug.LogWarning("Falten les referències de notificacions.");
            return;
        }

        GameObject notification =
            Instantiate(notificationPrefab, notificationContainer);

        PickupNotificationItem item =
            notification.GetComponent<PickupNotificationItem>();

        if (item == null)
        {
            Debug.LogError("El prefab no té PickupNotificationItem!");
            return;
        }

        Sonar(sonidoNotificacion);

        foreach (Recursos recurso in gameData.recursos)
        {
            if (recurso.tipo == tipo)
            {
                item.Setup(
                    recurso.imageObj,
                    "x" + amount + " " + GetResourceName(tipo)
                );
                return;
            }
        }
    }

    private string GetResourceName(TipoRecurso tipo)
    {
        switch (tipo)
        {
            case TipoRecurso.PlantaRoja: return "Planta roja";
            case TipoRecurso.FragmentoMetal: return "Fragment de metall";
            case TipoRecurso.Piedra: return "Pedra";
            case TipoRecurso.PlantaAzul: return "Planta blava";
            case TipoRecurso.Fluorita: return "Fluorita";
            case TipoRecurso.Mineral: return "Mineral";
            case TipoRecurso.Comida: return "Carn";
            default: return tipo.ToString();
        }
    }
    public string GetResourceNameByIndex(int indice)
    {
        if (gameData == null || gameData.recursos == null ||
            indice < 0 || indice >= gameData.recursos.Length)
        {
            return "";
        }

        return GetResourceName(gameData.recursos[indice].tipo);
    }

    public int GetCantidad(TipoRecurso tipo)
    {
        if (gameData == null || gameData.recursos == null)
            return 0;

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
        UpdateUI();
    }

    public void UpdateUI()
    {
        UpdateConsumiblesUI();

        if (gameData == null || gameData.recursos == null ||
            textos == null || imageInventory == null)
            return;

        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            if (i >= imageInventory.Length || i >= textos.Length)
                break;

            if (imageInventory[i] == null || textos[i] == null)
                continue;

            if (gameData.recursos[i].cantidad <= 0 || gameData.recursos[i].tipo == TipoRecurso.Comida)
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
                textos[i].text = "x" + gameData.recursos[i].cantidad;
            }
        }
    }

    private void UpdateClock()
    {
        if (clockText == null)
            return;

        clockText.text = GetTimeString();
    }

    private void EndDay()
    {
        if (gameManager == null || !gameManager.IsTimeExpired ||
            gameManager.ExpeditionDone)
            return;

        Debug.Log("S'ha acabat el temps! L'expedició ha finalitzat.");

        HandleExpeditionFailure();
    }

    public void HandleSuccessfulEscape()
    {
        Debug.Log("FADE: HandleSuccessfulEscape");
        if (gameManager == null || gameManager.ExpeditionDone)
            return;

        gameManager.ResolveExpedition(true);
        StartCoroutine(FadeToSummary(false, true));
    }

    public void HandleExpeditionFailure()
    {
        Debug.Log("FADE: HandleExpeditionFailure");
        if (gameManager == null || gameManager.ExpeditionDone)
            return;

        gameManager.ResolveExpedition(false);
        StartCoroutine(FadeToSummary(false, false));
    }

    public void HandlePlayerDeath()
    {
        Debug.Log("FADE: HandlePlayerDeath");
        if (gameManager == null || gameManager.ExpeditionDone)
            return;

        gameManager.ResolveExpedition(false);
        StartCoroutine(FadeToSummary(true, false));
    }

    private IEnumerator FadeToSummary(bool playerDied, bool escaped)
    {
        if (fadeImage != null)
        {
            if (playerDied)
            {
                Color redTransparent = new Color(deathColor.r, deathColor.g, deathColor.b, 0f);
                yield return Fade(redTransparent, deathColor, redFadeDuration);

                yield return Fade(deathColor, Color.black, blackFadeDuration);
            }
            else
            {
                yield return Fade(Color.clear, Color.black, blackFadeDuration);
            }
        }

        ShowExpeditionSummary(escaped);
    }

    private IEnumerator Fade(Color from, Color to, float duration)
    {
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            fadeImage.color = Color.Lerp(from, to, time / duration);
            yield return null;
        }

        fadeImage.color = to;
    }

    private void ShowExpeditionSummary(bool escaped)
    {
        if (gameData == null || gameData.recursos == null || gameManager == null)
            return;

        StringBuilder summary = new StringBuilder();

        summary.AppendLine(
            escaped ? "EXPEDICIÓ COMPLETADA" : "EXPEDICIÓ FALLIDA"
        );

        summary.AppendLine();

        bool hasResources = false;

        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            int collected = gameManager.GetCollectedThisExpedition(i);

            if (collected <= 0)
                continue;

            hasResources = true;

            int lost = escaped ? 0 : Mathf.CeilToInt(collected / 2f);
            int retained = collected - lost;

            string resourceLine =
                GetResourceName(gameData.recursos[i].tipo) + ": " +
                collected + " - " +
                "<color=#FF5555>" + lost + "</color> = " +
                "<color=#55DD77>" + retained + "</color>";

            summary.AppendLine(resourceLine);
        }

        if (!hasResources)
            summary.AppendLine("Cap recurs recollit.");

        if (expeditionSummaryText != null)
        {
            expeditionSummaryText.richText = true;
            expeditionSummaryText.text = summary.ToString();
        }

        UpdateUI();

        if (timeExpiredText != null)
            timeExpiredText.gameObject.SetActive(false);

        if (endDayPanel != null)
            endDayPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log(summary.ToString());
    }

    public void ContinueToShip()
    {
        Debug.Log("Tornant a la nau...");

        if (gameManager != null)
            gameManager.ConfirmExpeditionReturned();

        Time.timeScale = 1f;
        SceneFader.LoadScene(shipSceneName);
    }

    public string GetTimeString()
    {
        return gameManager != null
            ? gameManager.GetTimeString(startHour, endHour)
            : startHour.ToString("00") + ":00";
    }

    public float GetTimeNormalized()
    {
        return gameManager != null ? gameManager.GetTimeNormalized() : 0f;
    }

    public Receta PotionFinder()
    {
        return gameData.inventarioUsuario.Find(r => r.tipo == TipoCrafteo.Curacion);
    }

    public void ItemRemover(Receta _receta)
    {
        gameData.inventarioUsuario.Remove(_receta);
        UpdateUI();
    }

    public bool ConsumeItem(TipoRecurso _type, int _amount)
    {
        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            if (gameData.recursos[i].tipo != _type) continue;
            if (gameData.recursos[i].cantidad < _amount) return false;

            gameData.recursos[i].cantidad -= _amount;
            UpdateUI();
            return true;
        }
        return false;
    }

    public int GetCurrentDay()
    {
        return gameManager != null ? gameManager.CurrentDay : 1;
    }

    public int GetPotionCount()
    {
        if (gameData == null || gameData.inventarioUsuario == null)
        {
            return 0;
        }

        int count = 0;
        foreach (Receta receta in gameData.inventarioUsuario)
        {
            if (receta.tipo == TipoCrafteo.Curacion)
            {
                count++;
            }
        }
        return count;
    }

    private void UpdateConsumiblesUI()
    {
        BuscarTextosConsumibles();

        if (comidaText != null)
        {
            comidaText.text = "x" + GetCantidad(TipoRecurso.Comida);
        }

        if (curativosText != null)
        {
            curativosText.text = "x" + GetPotionCount();
        }
    }
    private void BuscarTextosConsumibles()
    {
        if (comidaText == null)
        {
            GameObject obj = GameObject.Find("ComidaText");
            if (obj != null)
            {
                comidaText = obj.GetComponent<Text>();
            }
        }

        if (curativosText == null)
        {
            GameObject obj = GameObject.Find("CurativosText");
            if (obj != null)
            {
                curativosText = obj.GetComponent<Text>();
            }
        }
    }

    private void BuscarTextosStats()
    {
        if (armaText == null)
        {
            GameObject obj = GameObject.Find("EspadaLVL");
            if (obj != null)
            {
                armaText = obj.GetComponentInChildren<Text>(true);   
            }
        }

        if (armaduraText == null)
        {
            GameObject obj = GameObject.Find("ArmaduraLVL");
            if (obj != null)
            {
                armaduraText = obj.GetComponentInChildren<Text>(true); 
            }
        }
    }
    private void BuscarTextosPausa()
    {
        GameObject panel = panelPausa;
        if (panel == null)
        {
            panel = GameObject.Find("CanvasPause");
        }

        if (panel == null)
        {
            return;
        }

        if (pausaArmaText == null)
        {
            pausaArmaText = BuscarTextoDentro(panel, "EspadaLVL");
        }

        if (pausaArmaduraText == null)
        {
            pausaArmaduraText = BuscarTextoDentro(panel, "ArmaduraLVL");
        }

        if (pausaVidaText == null)
        {
            pausaVidaText = BuscarTextoDentro(panel, "MaxLife");
        }
    }

    private Text BuscarTextoDentro(GameObject padre, string nombre)
    {
        Transform[] hijos = padre.GetComponentsInChildren<Transform>(true);

        foreach (Transform hijo in hijos)
        {
            if (hijo.name == nombre)
            {
                return hijo.GetComponentInChildren<Text>(true);
            }
        }

        return null;
    }

    public void AddRecetaInventario(Receta receta)
    {
        gameData.inventarioUsuario.Add(receta);
        UpdateUI();
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }
}