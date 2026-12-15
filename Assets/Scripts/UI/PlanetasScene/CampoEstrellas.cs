using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(RectTransform))]
public class CampoEstrellas : MonoBehaviour
{
    [Header("Estrellas")]
    [SerializeField]
    private Sprite[] sprites;             // repite uno para que salga más veces
    [SerializeField]
    private Color[] colores =
    {
        new Color(0.65f, 0.55f, 1f),      // morado
        new Color(0.62f, 0.82f, 1f),      // azul claro
        Color.white
    };
    [SerializeField]
    private int cantidad = 40;

    [Header("Tamaño (múltiplo entero del sprite, para no perder el pixel art)")]
    [SerializeField]
    private int escalaMin = 2;
    [SerializeField]
    private int escalaMax = 3;

    [Header("Reparto")]
    [SerializeField]
    private float margen = 50f;           // distancia mínima al borde de la pantalla

    [Header("Brillo")]
    [SerializeField, Range(0f, 1f)]
    private float brilloMin = 0.5f;
    [SerializeField, Range(0f, 1f)]
    private float brilloMax = 1f;
    [SerializeField, Range(0f, 1f)]
    private float probabilidadParpadeo = 0.7f;   // las demás se quedan fijas

    private void Start()
    {
        if (sprites == null || sprites.Length == 0)
        {
            return;
        }

        // Que este objeto ocupe todo el Canvas
        RectTransform zona = (RectTransform)transform;
        zona.anchorMin = Vector2.zero;
        zona.anchorMax = Vector2.one;
        zona.offsetMin = Vector2.zero;
        zona.offsetMax = Vector2.zero;

        Canvas.ForceUpdateCanvases();
        Rect r = zona.rect;

        for (int i = 0; i < cantidad; i++)
        {
            CrearEstrella(r);
        }
    }

    private void CrearEstrella(Rect r)
    {
        GameObject go = new GameObject("Estrella", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);

        Sprite sprite = sprites[Random.Range(0, sprites.Length)];
        Color color = colores[Random.Range(0, colores.Length)];
        color.a = Random.Range(brilloMin, brilloMax);

        Image imagen = go.GetComponent<Image>();
        imagen.sprite = sprite;
        imagen.color = color;
        imagen.raycastTarget = false;     // que no bloquee los clics
        imagen.SetNativeSize();

        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);

        int escala = Random.Range(escalaMin, escalaMax + 1);
        rt.sizeDelta *= escala;

        // posición redondeada para que no quede borroso
        float x = Mathf.Round(Random.Range(r.xMin + margen, r.xMax - margen));
        float y = Mathf.Round(Random.Range(r.yMin + margen, r.yMax - margen));
        rt.anchoredPosition = new Vector2(x, y);

        // se añade al final, cuando el color ya está puesto
        if (Random.value < probabilidadParpadeo)
        {
            go.AddComponent<EstrellaParpadeo>();
        }
    }
}