using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PlanetaSeleccion : MonoBehaviour
{
    [SerializeField]
    private string escenaDestino;
    [SerializeField]
    public bool startsExpedition = true;

    [Header("Sonidos")]
    [SerializeField]
    private AudioClip sonidoElegir;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Cargar);
    }

    private void Cargar()
    {
        if (string.IsNullOrEmpty(escenaDestino))
        {

        }
        else
        {
            Sonar(sonidoElegir);
            SceneFader.LoadScene(escenaDestino);
        }

        if (startsExpedition && GameManager.Instance.startsExpedition)
        {
            GameManager.Instance.BeginExpedition();
        }
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }
}