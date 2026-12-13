using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;


public class GeneradorCometas : MonoBehaviour
{
    [Header("Cometas")]
    [SerializeField]
    private Sprite[] sprites;             // los dibujos de cometa (el azul y el naranja)
    [SerializeField]
    private int escala = 3;               // tamaño: número entero para no romper el pixel art

    [Header("Cada cuánto sale uno (segundos)")]
    [SerializeField]
    private float esperaMin = 4f;
    [SerializeField]
    private float esperaMax = 10f;

    [Header("Velocidad (píxeles por segundo)")]
    [SerializeField]
    private float velocidadMin = 300f;
    [SerializeField]
    private float velocidadMax = 550f;

    private Rect zona;                    // la pantalla

    IEnumerator Start()
    {
        if (sprites == null || sprites.Length == 0)
        {
            Debug.LogWarning("GeneradorCometas: faltan los sprites de los cometas.", this);
            yield break;
        }

        // 1. Que este objeto ocupe todo el Canvas
        RectTransform rt = (RectTransform)transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.pivot = new Vector2(0.5f, 0.5f);

        Canvas.ForceUpdateCanvases();
        zona = rt.rect;

        // 2. Repetir siempre: esperar un rato y lanzar un cometa
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(esperaMin, esperaMax));
            LanzarCometa();
        }
    }

    private void LanzarCometa()
    {
        // 1. Dirección en diagonal: cada número es -1 o 1
        float dx = Random.value < 0.5f ? -1f : 1f;
        float dy = Random.value < 0.5f ? -1f : 1f;

        // 2. Sitio de salida, fuera de la pantalla, por el lado por el que entra
        float margen = 100f;
        float medioX = (zona.xMin + zona.xMax) / 2f;
        float medioY = (zona.yMin + zona.yMax) / 2f;
        Vector2 inicio;

        if (Random.value < 0.5f)
        {
            // entra por un lado (izquierda o derecha)
            float x = dx > 0 ? zona.xMin - margen : zona.xMax + margen;
            float y = dy > 0 ? Random.Range(zona.yMin, medioY) : Random.Range(medioY, zona.yMax);
            inicio = new Vector2(x, y);
        }
        else
        {
            // entra por arriba o por abajo
            float y = dy > 0 ? zona.yMin - margen : zona.yMax + margen;
            float x = dx > 0 ? Random.Range(zona.xMin, medioX) : Random.Range(medioX, zona.xMax);
            inicio = new Vector2(x, y);
        }

        // 3. Crear el cometa
        GameObject go = new GameObject("Cometa", typeof(RectTransform), typeof(Image), typeof(Cometa));
        go.transform.SetParent(transform, false);

        Image imagen = go.GetComponent<Image>();
        imagen.sprite = sprites[Random.Range(0, sprites.Length)];
        imagen.raycastTarget = false;     // que no bloquee los clics
        imagen.SetNativeSize();

        RectTransform cometaRT = (RectTransform)go.transform;
        cometaRT.anchorMin = new Vector2(0.5f, 0.5f);
        cometaRT.anchorMax = new Vector2(0.5f, 0.5f);
        cometaRT.pivot = new Vector2(0.5f, 0.5f);
        cometaRT.sizeDelta *= escala;
        cometaRT.anchoredPosition = inicio;

        // 4. El dibujo mira hacia abajo a la derecha: lo giramos (volteamos) según la dirección
        cometaRT.localScale = new Vector3(dx, -dy, 1f);

        // 5. Decirle al cometa hacia dónde y a qué velocidad
        float velocidad = Random.Range(velocidadMin, velocidadMax);
        go.GetComponent<Cometa>().Iniciar(new Vector2(dx, dy).normalized, velocidad, zona);
    }
}