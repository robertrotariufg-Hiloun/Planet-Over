using UnityEngine;
using UnityEngine.UI;


public class EfectoHolograma : MonoBehaviour
{
    [Header("Color")]
    [SerializeField]
    private Color colorLineas = new Color(0.6f, 1f, 1f, 0.10f);
    [SerializeField]
    private Color colorBarrido = new Color(0.6f, 1f, 1f, 0.16f);

    [Header("Líneas de escaneo")]
    [SerializeField]
    private float separacionLineas = 4f;  // píxeles entre una línea y la siguiente

    [Header("Franja de luz")]
    [SerializeField]
    private float alturaBarrido = 16f;
    [SerializeField]
    private float velocidadBarrido = 60f; // píxeles por segundo

    private RectTransform barrido;
    private float altoPanel;
    private float posicion;               // altura de la franja dentro del panel

    void Start()
    {
        Canvas.ForceUpdateCanvases();

        RectTransform panel = (RectTransform)transform;
        altoPanel = panel.rect.height;

        // 1. Una capa que recorta lo que se salga del panel
        RectTransform capa = CrearCapa(panel);

        // 2. Las líneas fijas y la franja que baja, dentro de esa capa
        CrearLineas(capa);
        CrearBarrido(capa);

        posicion = altoPanel;
    }

    void Update()
    {
        if (barrido == null)
        {
            return;
        }

        // La franja baja; al salir por abajo vuelve a empezar arriba
        posicion -= velocidadBarrido * Time.unscaledDeltaTime;

        if (posicion < -alturaBarrido)
        {
            posicion = altoPanel;
        }

        barrido.anchoredPosition = new Vector2(0f, Mathf.Round(posicion));
    }

    private RectTransform CrearCapa(RectTransform panel)
    {
        GameObject go = new GameObject("Efectos", typeof(RectTransform), typeof(RectMask2D));
        go.transform.SetParent(panel, false);

        RectTransform rt = (RectTransform)go.transform;
        Estirar(rt);

        return rt;
    }

    private void CrearLineas(RectTransform capa)
    {
        // Una textura de 1x4 píxeles que se repite hacia abajo: 2 con color y 2 vacíos
        Texture2D textura = new Texture2D(1, 4, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Point;
        textura.wrapMode = TextureWrapMode.Repeat;
        textura.SetPixels(new Color[] { colorLineas, colorLineas, Color.clear, Color.clear });
        textura.Apply();

        GameObject go = new GameObject("Lineas", typeof(RectTransform), typeof(RawImage));
        go.transform.SetParent(capa, false);

        RawImage imagen = go.GetComponent<RawImage>();
        imagen.texture = textura;
        imagen.raycastTarget = false;
        imagen.uvRect = new Rect(0f, 0f, 1f, altoPanel / separacionLineas);

        Estirar((RectTransform)go.transform);
    }

    private void CrearBarrido(RectTransform capa)
    {
        GameObject go = new GameObject("Barrido", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(capa, false);

        Image imagen = go.GetComponent<Image>();
        imagen.color = colorBarrido;
        imagen.raycastTarget = false;

        // Pegada abajo, de lado a lado, con la altura de la franja
        barrido = (RectTransform)go.transform;
        barrido.anchorMin = new Vector2(0f, 0f);
        barrido.anchorMax = new Vector2(1f, 0f);
        barrido.pivot = new Vector2(0.5f, 0f);
        barrido.sizeDelta = new Vector2(0f, alturaBarrido);
    }

    // Que un objeto ocupe todo el espacio de su padre
    private void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}