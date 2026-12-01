
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Header("Temps")]
    [SerializeField] private float dayDuration = 300f; // 5 minuts reals
    [SerializeField] private int startHour = 8;
    [SerializeField] private int endHour = 23;

    [Header("Interfície")]
    [SerializeField] private TMP_Text clockText;
    [SerializeField] private GameObject endDayPanel;
    [SerializeField] private Button continueButton;

    private float elapsedTime;
    private bool dayEnded;

    private void Start()
    {
        elapsedTime = 0f;
        dayEnded = false;

        endDayPanel.SetActive(false);

        continueButton.onClick.AddListener(ContinueToShip);

        UpdateClock();

        Debug.Log("Dia iniciat. Hora: 08:00");
    }

    private void Update()
    {
        if (dayEnded)
            return;

        elapsedTime += Time.deltaTime;

        UpdateClock();

        if (elapsedTime >= dayDuration)
        {
            EndDay();
        }
    }

    // Actualitza el rellotge digital
    private void UpdateClock()
    {
        float progress = Mathf.Clamp01(elapsedTime / dayDuration);

        float totalGameMinutes =
            (endHour - startHour) * 60f * progress;

        int currentHour = startHour +
            Mathf.FloorToInt(totalGameMinutes / 60f);

        int currentMinute =
            Mathf.FloorToInt(totalGameMinutes % 60f);

        clockText.text = currentHour.ToString("00") +
                         ":" +
                         currentMinute.ToString("00");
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
}
