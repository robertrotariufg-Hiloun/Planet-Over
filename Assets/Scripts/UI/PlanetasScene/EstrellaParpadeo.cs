using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class EstrellaParpadeo : MonoBehaviour
{
    [Header("Brillo")]
    [SerializeField, Range(0f, 1f)]
    private float brilloMinimo = 0.25f;   // 0 = se apaga del todo, 1 = no parpadea

    [Header("Velocidad (parpadeos por segundo)")]
    [SerializeField]
    private float velocidadMin = 0.3f;
    [SerializeField]
    private float velocidadMax = 0.9f;

    private Image imagen;
    private Color colorBase;
    private float velocidad;
    private float fase;

    private void Awake()
    {
        imagen = GetComponent<Image>();
        colorBase = imagen.color;

        velocidad = Random.Range(velocidadMin, velocidadMax);
        fase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        // onda suave entre 0 y 1
        float onda = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * velocidad * Mathf.PI * 2f + fase);
        float brillo = Mathf.Lerp(brilloMinimo, 1f, onda);

        Color c = colorBase;
        c.a = colorBase.a * brillo;
        imagen.color = c;
    }
}