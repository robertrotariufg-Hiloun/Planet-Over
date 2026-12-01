using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPanel : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField]
    private Slider volumeSlider;
    [SerializeField]
    private Toggle fullscreenToggle;
    [SerializeField]
    private TMP_Dropdown qualityDropdown;
    [SerializeField]
    private TMP_Dropdown resolutionDropdown;
    [SerializeField]
    private TMP_Dropdown fpsDropdown;                                  // NUEVO

    private List<Resolution> resolutions = new List<Resolution>();
    private int[] fpsOptions = { 30, 60, 120, 144, -1 };               // NUEVO (-1 = sin límite)

    void OnEnable()
    {
        SetupQualityDropdown();
        SetupResolutionDropdown();
        SetupFpsDropdown();                                            // NUEVO
        LoadSettings();
    }

    private void SetupQualityDropdown()
    {
        if (qualityDropdown == null)
        {
            return;
        }

        qualityDropdown.ClearOptions();
        List<string> qualityNames = new List<string>(QualitySettings.names);
        qualityDropdown.AddOptions(qualityNames);
    }

    private void SetupResolutionDropdown()
    {
        if (resolutionDropdown == null)
        {
            return;
        }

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

    // NUEVO
    private void SetupFpsDropdown()
    {
        if (fpsDropdown == null)
        {
            return;
        }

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

    private void LoadSettings()
    {
        float savedVolume = PlayerPrefs.GetFloat("volume", 1f);
        bool savedFullscreen = PlayerPrefs.GetInt("fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        int savedQuality = PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel());
        int savedResolution = PlayerPrefs.GetInt("resolution", GetCurrentResolutionIndex());
        int savedFps = PlayerPrefs.GetInt("fps", 1);                   // NUEVO (1 = 60 FPS por defecto)

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(savedVolume);
            AudioListener.volume = savedVolume;
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.SetIsOnWithoutNotify(savedFullscreen);
        }

        if (qualityDropdown != null)
        {
            qualityDropdown.SetValueWithoutNotify(savedQuality);
        }

        if (resolutionDropdown != null && savedResolution < resolutions.Count)
        {
            resolutionDropdown.SetValueWithoutNotify(savedResolution);
        }

        // NUEVO
        if (fpsDropdown != null && savedFps < fpsOptions.Length)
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

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("volume", value);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("fullscreen", isFullscreen ? 1 : 0);
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("quality", qualityIndex);

        SetFps(PlayerPrefs.GetInt("fps", 1));                          // CAMBIO: volver a aplicar los FPS
    }

    public void SetResolution(int resolutionIndex)
    {
        if (resolutionIndex >= resolutions.Count)
        {
            return;
        }

        Resolution res = resolutions[resolutionIndex];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        PlayerPrefs.SetInt("resolution", resolutionIndex);
    }

    // NUEVO
    public void SetFps(int fpsIndex)
    {
        if (fpsIndex >= fpsOptions.Length)
        {
            return;
        }

        QualitySettings.vSyncCount = 0;                                // apagar VSync, si no, ignora el límite
        Application.targetFrameRate = fpsOptions[fpsIndex];
        PlayerPrefs.SetInt("fps", fpsIndex);
    }

    public void ApplySettings()
    {
        PlayerPrefs.Save();
    }

    public void ClosePanel()
    {
        PlayerPrefs.Save();
        gameObject.SetActive(false);
    }
}