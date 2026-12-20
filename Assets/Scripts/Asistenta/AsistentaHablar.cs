using UnityEngine;
using UnityEngine.UI;

public class AsistentaHablar : MonoBehaviour
{
    [Header("Interaccion")]
    [SerializeField]
    private GameObject promptCanvas;        // el cartel de "Pulsa E"
    [SerializeField]
    private KeyCode interactKey = KeyCode.E;

    [Header("Bocadillo")]
    [SerializeField]
    private GameObject bocadillo;           // el World Canvas sobre su cabeza
    [SerializeField]
    private Text textoBocadillo;            // el texto de dentro del bocadillo
    [SerializeField]
    private float duracion = 6f;            // segundos que se queda el bocadillo

    [Header("Frases")]
    [SerializeField]
    private string[] frases =
    {
        "HAS HECHO YA LA EXPEDICION O ESTAS EN ELLO?",
        "SABIAS QUE PUEDES CRAFTEAR EN LA SALA DE CRAFTEO?",
        "DORMIR TE HACE RECUPERAR VIDA",
        "MEJORAR TUS STATS TE AYUDARA EN LAS EXPEDICIONES",
        "MATA A LOS REPTILIANOS PARA CONSEGUIR CARNE FRESCA"
    };

    private bool playerInside;
    private int ultimaFrase = -1;           // para no repetir la misma frase dos veces seguidas
    private float tiempoRestante;           // cuánto le queda al bocadillo

    void Start()
    {
        if (promptCanvas != null)
        {
            promptCanvas.SetActive(false);
        }

        if (bocadillo != null)
        {
            bocadillo.SetActive(false);
        }
    }

    void Update()
    {
        // Cuenta atrás del bocadillo
        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;

            if (tiempoRestante <= 0)
            {
                bocadillo.SetActive(false);
            }
        }

        // Pulsar E dentro de la zona
        if (playerInside == true && Input.GetKeyDown(interactKey))
        {
            Hablar();
        }
    }

    private void Hablar()
    {
        if (frases.Length == 0)
        {
            return;
        }

        // Elegir una frase al azar, distinta de la anterior
        int indice = Random.Range(0, frases.Length);

        if (frases.Length > 1)
        {
            while (indice == ultimaFrase)
            {
                indice = Random.Range(0, frases.Length);
            }
        }

        ultimaFrase = indice;

        bocadillo.SetActive(true);                                              // primero encender
        textoBocadillo.GetComponent<TextoDialogoIA>().Escribir(frases[indice]);  // luego escribir
        tiempoRestante = duracion;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = true;

            if (promptCanvas != null)
            {
                promptCanvas.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = false;

            if (promptCanvas != null)
            {
                promptCanvas.SetActive(false);
            }

            // Si te vas, deja de hablar
            bocadillo.SetActive(false);
            tiempoRestante = 0;
        }
    }
}
