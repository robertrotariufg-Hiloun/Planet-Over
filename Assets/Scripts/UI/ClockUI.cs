using TMPro;
using UnityEngine;

public class ClockUI : MonoBehaviour
{
    [Header("Referències")]
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform arrow;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text timeText;

    [Header("Configuració de l'agulla")]
    [SerializeField] private float startAngle = 90f;
    [SerializeField] private float endAngle = -90f;

    [Header("Dia")]
    [SerializeField] private int currentDay = 1;

    private void Start()
    {
        if (levelManager == null)
            levelManager = FindObjectOfType<LevelManager>();

        if (levelManager == null)
            Debug.LogError("ClockUI: No s'ha trobat LevelManager!");

        UpdateClockUI();
    }

    private void Update()
    {
        if (levelManager == null)
            return;

        UpdateClockUI();
    }

    private void UpdateClockUI()
    {
        // Actualitza el text del dia
        if (dayText != null)
            dayText.text = "Dia " + currentDay;

        // Actualitza l'hora
        if (timeText != null)
            timeText.text = levelManager.GetTimeString();

        // Gira l'agulla segons el temps transcorregut
        if (arrow != null)
        {
            float progress = levelManager.GetTimeNormalized();

            float angle = Mathf.Lerp(
                startAngle,
                endAngle,
                progress
            );

            arrow.localRotation = Quaternion.Euler(0, 0, angle);
        }
    }

    public void SetDay(int day)
    {
        currentDay = day;
    }
}
