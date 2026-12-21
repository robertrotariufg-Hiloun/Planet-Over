using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Cinematica : MonoBehaviour
{
    [SerializeField]
    private VideoPlayer video;                 
    [SerializeField]
    private float duracion = 5f;               
    [SerializeField]
    private string siguienteEscena = "Nave";   
    [SerializeField]
    private bool sePuedeSaltar = true;         
    [SerializeField]
    private bool reiniciarPartida = false;     

    private float tiempo;
    private bool cargando;

    void Start()
    {
        if (AudioManager.instance != null)
        {
            AudioSource[] fuentes = AudioManager.instance.GetComponentsInChildren<AudioSource>();
            foreach (AudioSource fuente in fuentes)
            {
                fuente.Stop();
            }
        }

        if (video != null)
        {
            video.isLooping = false;                 
            video.loopPointReached += AlAcabarVideo;   
        }
    }

    void Update()
    {
        if (cargando == true)
        {
            return;
        }

        if (sePuedeSaltar == true && Input.anyKeyDown)
        {
            Terminar();
            return;
        }

        if (video == null)
        {
            tiempo += Time.deltaTime;

            if (tiempo >= duracion)
            {
                Terminar();
            }
        }
    }

    private void AlAcabarVideo(VideoPlayer vp)
    {
        Terminar();
    }

    private void Terminar()
    {
        if (cargando == true)
        {
            return;
        }

        cargando = true;

        if (reiniciarPartida == true && GameManager.Instance != null)
        {
            GameManager.Instance.ResetRun();
        }

        if (string.IsNullOrEmpty(siguienteEscena) == false)
        {
            SceneManager.LoadScene(siguienteEscena);
        }
    }
}
