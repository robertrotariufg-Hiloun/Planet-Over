using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicionController : MonoBehaviour
{
    [Header("Zoom")]
    [SerializeField]
    private float escalaInicial = 1f;
    [SerializeField]
    private float escalaFinal = 3f;

    [Header("Tiempo")]
    [SerializeField]
    private float duracion = 4f;

    [Header("Escena")]
    [SerializeField]
    private string siguienteEscena;

    [Header("Sonidos")]
    [SerializeField]
    private AudioClip sonidoVuelo;

    private float tiempo;

    void Start()
    {
        transform.localScale = new Vector3(escalaInicial, escalaInicial, 1);
        Sonar(sonidoVuelo);
    }

    void Update()
    {
        tiempo += Time.deltaTime;

        float progreso = Mathf.Clamp01(tiempo / duracion);

        progreso = progreso * progreso;

        float escala = Mathf.Lerp(escalaInicial, escalaFinal, progreso);
        transform.localScale = new Vector3(escala, escala, 1);

        if (tiempo >= duracion)
        {
            SceneFader.LoadScene(siguienteEscena);
            enabled = false;
        }
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }
}