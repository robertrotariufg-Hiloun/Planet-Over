using UnityEngine;
using UnityEngine.SceneManagement;

public class Cinematica : MonoBehaviour
{
    [SerializeField]
    private float duracion = 10f;                
    [SerializeField]
    private string siguienteEscena = "Nave"; 
    [SerializeField]
    private bool sePuedeSaltar = true;       
    [SerializeField]
    private bool reiniciarPartida = false;     

    private float tiempo;
    private bool cargando;

    void Update()
    {
        if (cargando == true)
        {
            return;
        }

        tiempo += Time.deltaTime;

        bool saltar = sePuedeSaltar == true && Input.anyKeyDown;

        if (tiempo >= duracion || saltar == true)
        {
            Terminar();
        }
    }

    private void Terminar()
    {
        cargando = true;

        // Si la partida ha acabado, borrar el progreso para que la siguiente empiece de cero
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
