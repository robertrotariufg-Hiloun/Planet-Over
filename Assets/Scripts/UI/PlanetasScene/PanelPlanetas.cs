using TMPro;
using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(CanvasGroup))]
public class PanelPlanetas : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField]
    private Image imagenPlaneta;
    [SerializeField]
    private TMP_Text nombreTexto;
    [SerializeField]
    private TMP_Text funcionTexto;        // opcional
    [SerializeField]
    private TMP_Text descripcionTexto;    // opcional

    [Header("Aparición")]
    [SerializeField]
    private float velocidad = 5f;         // más alto = aparece y desaparece más rápido

    [Header("Holograma")]
    [SerializeField]
    private Color tinteImagen = new Color(0.6f, 0.95f, 1f, 0.95f);   // tiñe la imagen de cian
    [SerializeField, Range(0f, 0.5f)]
    private float intensidadParpadeo = 0.15f;
    [SerializeField]
    private float amplitudFlotacion = 3f; // píxeles que sube y baja la imagen

    private CanvasGroup grupo;
    private RectTransform rt;
    private Vector2 posicionImagen;       // dónde está la imagen cuando no flota

    private float objetivo;               // 0 = escondido, 1 = visible
    private float progreso;               // por dónde va la aparición (de 0 a 1)

    private float proximoFallo;           // cuándo será el próximo fallo del holograma
    private float finFallo;

    void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        rt = (RectTransform)transform;

        grupo.blocksRaycasts = false;     // que no bloquee los clics ni el ratón
        grupo.interactable = false;

        imagenPlaneta.preserveAspect = true;
        imagenPlaneta.color = tinteImagen;
        imagenPlaneta.raycastTarget = false;
        posicionImagen = imagenPlaneta.rectTransform.anchoredPosition;

        proximoFallo = Time.unscaledTime + Random.Range(2f, 5f);

        ActualizarVisual();               // empieza escondido
    }

    void Update()
    {
        // 1. Subir o bajar el progreso poco a poco hacia el objetivo
        progreso = Mathf.MoveTowards(progreso, objetivo, velocidad * Time.unscaledDeltaTime);

        // 2. Aplicar el aspecto
        ActualizarVisual();
    }

    private void ActualizarVisual()
    {
        // Despliegue: el panel crece de abajo hacia arriba (frena al final)
        float despliegue = 1f - (1f - progreso) * (1f - progreso);
        rt.localScale = new Vector3(1f, despliegue, 1f);

        // Transparencia: aparece con el progreso y tiembla un poco
        grupo.alpha = progreso * Parpadeo();

        // La imagen flota arriba y abajo (redondeado para no perder el pixel art)
        float subida = Mathf.Round(Mathf.Sin(Time.unscaledTime * 2f) * amplitudFlotacion);
        imagenPlaneta.rectTransform.anchoredPosition = posicionImagen + new Vector2(0f, subida);
    }

    // Devuelve un número cercano a 1 que baja un poco de vez en cuando
    private float Parpadeo()
    {
        // 1. Temblor suave y continuo
        float valor = 1f - intensidadParpadeo * Mathf.PerlinNoise(Time.unscaledTime * 12f, 0f);

        // 2. De vez en cuando, un fallo muy rápido en el que casi se apaga
        if (Time.unscaledTime >= proximoFallo)
        {
            finFallo = Time.unscaledTime + 0.06f;
            proximoFallo = Time.unscaledTime + Random.Range(2f, 5f);
        }

        if (Time.unscaledTime < finFallo)
        {
            valor *= 0.4f;
        }

        return valor;
    }

    // Lo llama el PlanetaHover al entrar el ratón
    public void Mostrar(string nombre, string funcion, string descripcion, Sprite imagen)
    {
        nombreTexto.text = nombre;

        if (funcionTexto != null)
        {
            funcionTexto.text = funcion;
        }

        if (descripcionTexto != null)
        {
            descripcionTexto.text = descripcion;
        }

        imagenPlaneta.sprite = imagen;
        objetivo = 1f;
    }

    // Lo llama el PlanetaHover al salir el ratón
    public void Ocultar()
    {
        objetivo = 0f;
    }
}