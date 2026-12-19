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
    private TMP_Text funcionTexto;
    [SerializeField]
    private TMP_Text descripcionTexto;

    [Header("Aparición")]
    [SerializeField]
    private float velocidad = 5f;

    [Header("Holograma")]
    [SerializeField]
    private Color tinteImagen = new Color(0.6f, 0.95f, 1f, 0.95f);
    [SerializeField, Range(0f, 0.5f)]
    private float intensidadParpadeo = 0.15f;
    [SerializeField]
    private float amplitudFlotacion = 3f;

    [Header("Sonidos")]
    [SerializeField]
    private AudioClip sonidoEncender;
    [SerializeField]
    private AudioClip sonidoApagar;

    private CanvasGroup grupo;
    private RectTransform rt;
    private Vector2 posicionImagen;

    private float objetivo;
    private float progreso;

    private bool encendido;

    private float proximoFallo;
    private float finFallo;

    void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        rt = (RectTransform)transform;

        grupo.blocksRaycasts = false;
        grupo.interactable = false;

        imagenPlaneta.preserveAspect = true;
        imagenPlaneta.color = tinteImagen;
        imagenPlaneta.raycastTarget = false;
        posicionImagen = imagenPlaneta.rectTransform.anchoredPosition;

        proximoFallo = Time.unscaledTime + Random.Range(2f, 5f);

        ActualizarVisual();
    }

    void Update()
    {
        progreso = Mathf.MoveTowards(progreso, objetivo, velocidad * Time.unscaledDeltaTime);

        if (encendido && objetivo == 0f && progreso < 0.85f)
        {
            encendido = false;
            Sonar(sonidoApagar);
        }

        ActualizarVisual();
    }

    private void ActualizarVisual()
    {
        float despliegue = 1f - (1f - progreso) * (1f - progreso);
        rt.localScale = new Vector3(1f, despliegue, 1f);

        grupo.alpha = progreso * Parpadeo();

        float subida = Mathf.Round(Mathf.Sin(Time.unscaledTime * 2f) * amplitudFlotacion);
        imagenPlaneta.rectTransform.anchoredPosition = posicionImagen + new Vector2(0f, subida);
    }

    private float Parpadeo()
    {
        float valor = 1f - intensidadParpadeo * Mathf.PerlinNoise(Time.unscaledTime * 12f, 0f);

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

        if (!encendido)
        {
            encendido = true;
            Sonar(sonidoEncender);
        }
    }

    public void Ocultar()
    {
        objetivo = 0f;
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }
}