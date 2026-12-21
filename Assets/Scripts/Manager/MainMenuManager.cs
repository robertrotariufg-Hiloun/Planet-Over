using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField]
    private string Nave = "Nave";
    [SerializeField]
    private GameObject settingsPanel;

    [Header("Sonidos")]
    [SerializeField] 
    private AudioClip sonidoConfirmar;   // ui_confirmar
    [SerializeField] 
    private AudioClip sonidoClick;       // ui_click
    [SerializeField] 
    private AudioClip sonidoCancelar;    // ui_cancelar

    private void Start()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetRun();
        }
    }

    public void Play()
    {
        Sonar(sonidoConfirmar);                 // NUEVO 2
        SceneFader.LoadScene(Nave);
    }

    public void OpenSettings()
    {
        Sonar(sonidoClick);                     // NUEVO 2
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        Sonar(sonidoCancelar);                  // NUEVO 2
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Sonar(sonidoCancelar);                  // NUEVO 2
        StartCoroutine(SalirTrasSonido());      
    }

    private IEnumerator SalirTrasSonido()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        Application.Quit();
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }

}