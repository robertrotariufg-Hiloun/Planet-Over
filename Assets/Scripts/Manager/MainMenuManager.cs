using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] 
    private string Nave = "Nave";
    [SerializeField] 
    private GameObject settingsPanel;
    
    private void Start()
    {
        Time.timeScale = 1f;
    }

    public void Play()
    {
        SceneFader.LoadScene(Nave);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}