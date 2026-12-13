using UnityEngine;
using UnityEngine.SceneManagement;

public class ZoomIntro : MonoBehaviour
{
    [Header("Zoom")]
    [SerializeField]
    private float escalaInicial = 1f;     // tamaño al empezar
    [SerializeField]
    private float escalaFinal = 3f;       // tamaño al terminar

    [Header("Tiempo")]
    [SerializeField]
    private float duracion = 4f;          // segundos que dura

    [Header("Escena")]
    [SerializeField]
    private string siguienteEscena;       // nombre de la escena que se abre después

    private float tiempo;                 // cuánto tiempo ha pasado

    void Start()
    {
        transform.localScale = new Vector3(escalaInicial, escalaInicial, 1);
    }

    void Update()
    {
        // 1. Contar el tiempo
        tiempo += Time.deltaTime;

        // 2. Calcular cuánto llevamos (de 0 a 1)
        float progreso = Mathf.Clamp01(tiempo / duracion);

        // 3. Que acelere al final, como si te acercaras cada vez más rápido
        progreso = progreso * progreso;

        // 4. Agrandar la imagen
        float escala = Mathf.Lerp(escalaInicial, escalaFinal, progreso);
        transform.localScale = new Vector3(escala, escala, 1);

        // 5. Cuando pasa el tiempo, cambiar de escena
        if (tiempo >= duracion)
        {
            SceneFader.LoadScene(siguienteEscena);
            enabled = false;   // para que no intente cargarla dos veces
        }
    }
}