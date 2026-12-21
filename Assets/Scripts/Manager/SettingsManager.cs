using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Ajustes")]
    [SerializeField]
    private Slider volumeSlider;
    [SerializeField]
    private Toggle fullscreenToggle;
    [SerializeField]
    private TMP_Dropdown qualityDropdown;
    [SerializeField]
    private TMP_Dropdown resolutionDropdown;
    [SerializeField]
    private TMP_Dropdown fpsDropdown;

    [Header("Botones")]
    [SerializeField]
    private Button applyButton;
    [SerializeField]
    private Button returnButton;

    private List<Resolution> resolutions = new List<Resolution>();
    private static int[] fpsOptions = { 30, 60, 120, 144, -1 };   // -1 = sin límite


    // AL ARRANCAR EL JUEGO //

    // Se ejecuta solo una vez al abrir el juego, sin ponerlo en ningún objeto
    [RuntimeInitializeOnLoadMethod]
    private static void ApplySavedSettingsOnStart()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);

        if (PlayerPrefs.HasKey("quality"))
        {
            QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("quality"));
        }

        ApplyFps(PlayerPrefs.GetInt("fps", 1));
    }


    // AL ABRIR EL PANEL //

    void Awake()
    {
        // Conectar los botones por código (solo una vez)
        applyButton.onClick.AddListener(ApplySettings);
        returnButton.onClick.AddListener(ClosePanel);
    }

    void OnEnable()
    {
        SetupQualityDropdown();
        SetupResolutionDropdown();
        SetupFpsDropdown();
        LoadSettings();
    }

    private void SetupQualityDropdown()
    {
        qualityDropdown.ClearOptions();
        List<string> qualityNames = new List<string>(QualitySettings.names);
        qualityDropdown.AddOptions(qualityNames);
    }

    private void SetupResolutionDropdown()
    {
        resolutions.Clear();
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        foreach (Resolution res in Screen.resolutions)
        {
            string label = res.width + " x " + res.height;
            if (!options.Contains(label))
            {
                options.Add(label);
                resolutions.Add(res);
            }
        }

        resolutionDropdown.AddOptions(options);
    }

    private void SetupFpsDropdown()
    {
        fpsDropdown.ClearOptions();

        List<string> options = new List<string>();
        foreach (int fps in fpsOptions)
        {
            if (fps == -1)
            {
                options.Add("Sin límite");
            }
            else
            {
                options.Add(fps + " FPS");
            }
        }

        fpsDropdown.AddOptions(options);
    }

    // Pone en el panel los valores que había guardados
    private void LoadSettings()
    {
        volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("volume", 1f));
        fullscreenToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt("fullscreen", Screen.fullScreen ? 1 : 0) == 1);
        qualityDropdown.SetValueWithoutNotify(PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel()));

        int savedResolution = PlayerPrefs.GetInt("resolution", GetCurrentResolutionIndex());
        if (savedResolution < resolutions.Count)
        {
            resolutionDropdown.SetValueWithoutNotify(savedResolution);
        }

        int savedFps = PlayerPrefs.GetInt("fps", 1);
        if (savedFps < fpsOptions.Length)
        {
            fpsDropdown.SetValueWithoutNotify(savedFps);
        }
    }

    private int GetCurrentResolutionIndex()
    {
        for (int i = 0; i < resolutions.Count; i++)
        {
            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                return i;
            }
        }

        return 0;
    }


    // BOTONES //

    public void ApplySettings()
    {
        // Volumen
        AudioListener.volume = volumeSlider.value;
        PlayerPrefs.SetFloat("volume", volumeSlider.value);

        // Calidad (antes que los FPS, porque la calidad puede volver a encender el VSync)
        QualitySettings.SetQualityLevel(qualityDropdown.value);
        PlayerPrefs.SetInt("quality", qualityDropdown.value);

        // FPS
        ApplyFps(fpsDropdown.value);
        PlayerPrefs.SetInt("fps", fpsDropdown.value);

        // Resolución y pantalla completa (van juntas)
        bool fullscreen = fullscreenToggle.isOn;
        int resolutionIndex = resolutionDropdown.value;

        if (resolutionIndex < resolutions.Count)
        {
            Resolution res = resolutions[resolutionIndex];
            Screen.SetResolution(res.width, res.height, fullscreen);
        }

        PlayerPrefs.SetInt("fullscreen", fullscreen ? 1 : 0);
        PlayerPrefs.SetInt("resolution", resolutionIndex);

        // Guardar en el disco
        PlayerPrefs.Save();
        Debug.Log("Ajustes aplicados y guardados");
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);

        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
        {
            levelManager.VolverAPausa();
        }
    }


    // AYUDA //

    private static void ApplyFps(int fpsIndex)
    {
        if (fpsIndex < 0 || fpsIndex >= fpsOptions.Length)
        {
            return;
        }

        QualitySettings.vSyncCount = 0;   // apagar VSync, si no, ignora el límite
        Application.targetFrameRate = fpsOptions[fpsIndex];
    }
}