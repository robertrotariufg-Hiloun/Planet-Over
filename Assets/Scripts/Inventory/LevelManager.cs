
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
    [SerializeField] private float dayDuration = 300f;
    [SerializeField] private int startHour = 8;
    [SerializeField] private int endHour = 23;

    [Header("Interfície")]
    [SerializeField] private TMP_Text clockText;
    [SerializeField] private GameObject endDayPanel;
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

    // Estat persistent entre escenes.
    private static float elapsedTime;
    private static bool sessionInitialized;
    private static bool timeExpired;
    private static bool expeditionResolved;
    private static int[] resourcesCollected;

    [Header("Inventario (esquina)")]
    public Text[] textos;
    public GameObject[] imageInventory;

    [Header("Notificacions de recursos")]
    [SerializeField] private GameObject notificationPrefab;
    [SerializeField] private Transform notificationContainer;

    [Header("UI")]
    [SerializeField] private GameObject panelPausa;

    [SerializeField]
    [FormerlySerializedAs("espadaText")]
    private Text armaText;

    [SerializeField] private Text armaduraText;
    [SerializeField] private GameObject panelLoading;
    [SerializeField] private Animator loading;

    [Header("Crafteos")]
    public List<Receta> todosObjetos;

    [Header("Niveles")]
    public Receta armaActual;
    public Receta armaduraActual;
    [SerializeField] public bool expeditionDone;

    [SerializeField] private AudioClip musica;

    private bool IsShipScene
    {
        get { return SceneManager.GetActiveScene().name == shipSceneName; }
    }

    private void Start()
    {
        if (fadeImage != null)
        {
            fadeImage.color = Color.clear;
        }

        // Inicialitzar l'expedició només una vegada.
        if (!sessionInitialized)
        {
            elapsedTime = 0f;
            timeExpired = false;
            expeditionResolved = false;

            if (gameData != null && gameData.recursos != null)
                resourcesCollected = new int[gameData.recursos.Length];

            sessionInitialized = true;

            Debug.Log("Nova expedició iniciada.");
        }

        if (endDayPanel != null)
            endDayPanel.SetActive(false);

        if (timeExpiredText != null)
            timeExpiredText.gameObject.SetActive(timeExpired);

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

        // A la nau no passa el temps.
        // Tampoc quan s'ha acabat o resolt l'expedició.
        if (IsShipScene || timeExpired || expeditionResolved)
            return;

        // També s'atura durant diàlegs amb Time.timeScale = 0.
        elapsedTime += Time.deltaTime;

        UpdateClock();

        if (elapsedTime >= dayDuration)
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
            Time.timeScale = 0f;
        }
        else
        {
            panelPausa.SetActive(false);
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
        ResetExpedition();
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void Reiniciar()
    {
        ResetExpedition();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ActualizarStats()
    {
        if (armaText == null || armaduraText == null)
            return;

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

    // Recollir recursos.
    public void AddItem(TipoRecurso tipo, int amount)
    {
        Debug.Log("LEVEL MANAGER: AddItem executat! Recurs: " + tipo);

        if (gameData == null || gameData.recursos == null)
            return;

        bool found = false;

        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            if (gameData.recursos[i].tipo == tipo)
            {
                gameData.recursos[i].cantidad =
                    Mathf.Max(0, gameData.recursos[i].cantidad + amount);

                if (amount > 0 && resourcesCollected != null &&
                    i < resourcesCollected.Length)
                {
                    resourcesCollected[i] += amount;
                }

                found = true;
                break;
            }
        }

        if (!found)
        {
            Debug.LogWarning("No s'ha trobat el recurs: " + tipo);
            return;
        }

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
    }

    public void UpdateUI()
    {
        if (gameData == null || gameData.recursos == null ||
            textos == null || imageInventory == null)
            return;

        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            if (i >= imageInventory.Length || i >= textos.Length)
                break;

            if (imageInventory[i] == null || textos[i] == null)
                continue;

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
                textos[i].text = "x" + gameData.recursos[i].cantidad;
            }
        }
    }

    // Rellotge.
    private void UpdateClock()
    {
        if (clockText == null)
            return;

        clockText.text = GetTimeString();
    }

    // Quan s'acaba el temps, finalitza l'expedició.
    private void EndDay()
    {
        if (timeExpired || expeditionResolved)
            return;

        timeExpired = true;
        elapsedTime = dayDuration;

        UpdateClock();

        Debug.Log("S'ha acabat el temps! Expedicio finalitzada.");

        HandleExpeditionFailure();
    }

    // Escapada correcta.
    public void HandleSuccessfulEscape()
    {
        Debug.Log("FADE: HandleSuccessfulEscape");
        if (expeditionResolved)
            return;

        expeditionResolved = true;
        StartCoroutine(FadeToSummary(false, true));  
    }

    // Mort del jugador o temps esgotat.
    public void HandleExpeditionFailure()
    {
        Debug.Log("FADE: HandleExpeditionFailure");
        if (expeditionResolved)
        {
            return;
        }   

        expeditionResolved = true;
        StartCoroutine(FadeToSummary(false, false));
    }

    public void HandlePlayerDeath()
    {
        Debug.Log("FADE: HandlePlayerDeath");
        if (expeditionResolved)
        {
            return;
        }

        expeditionResolved = true;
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

    // Resum: recollit - perdut = conservat.
    private void ShowExpeditionSummary(bool escaped)
    {
        if (gameData == null || gameData.recursos == null)
            return;

        StringBuilder summary = new StringBuilder();

        summary.AppendLine(
            escaped ? "EXPEDICIÓ COMPLETADA" : "EXPEDICIÓ FALLIDA"
        );

        summary.AppendLine();

        bool hasResources = false;

        for (int i = 0; i < gameData.recursos.Length; i++)
        {
            if (resourcesCollected == null ||
                i >= resourcesCollected.Length)
                break;

            int collected = resourcesCollected[i];

            if (collected <= 0)
                continue;

            hasResources = true;

            // Es perd la meitat, arrodonint cap amunt.
            int lost = escaped ? 0 : Mathf.CeilToInt(collected / 2f);
            int retained = collected - lost;

            if (lost > 0)
            {
                gameData.recursos[i].cantidad =
                    Mathf.Max(0, gameData.recursos[i].cantidad - lost);
            }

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

    // CONTINUAR sempre torna a la nau amb fade.
    public void ContinueToShip()
    {
        Debug.Log("Tornant a la nau...");

        Time.timeScale = 1f;
        SceneFader.LoadScene(shipSceneName);
        sessionInitialized = false;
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

    public static void ResetExpedition()
    {
        elapsedTime = 0f;
        timeExpired = false;
        expeditionResolved = false;
        resourcesCollected = null;
        sessionInitialized = false;
    }

    public Receta PotionFinder()
    {
        return gameData.inventarioUsuario.Find(r => r.tipo == TipoCrafteo.Curacion);
    }

    public void ItemRemover(Receta _receta)
    {
        gameData.inventarioUsuario.Remove(_receta);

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



}
