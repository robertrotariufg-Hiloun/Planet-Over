using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TextoDialogoIA : MonoBehaviour
{
    [SerializeField]
    private float velocidad = 0.04f;

    [Header("Sonido")]
    [SerializeField]
    private bool sonar = true;
    [SerializeField]
    private AudioClip[] sonidosLetra;
    [SerializeField]
    private int cadaCuantasLetras = 2;

    [SerializeField]
    private RectTransform icono;      
    [SerializeField]
    private float margen = 55f;

    private Text texto;
    private Coroutine escribiendo;

    void Awake()
    {
        texto = GetComponent<Text>();
    }

    public void Escribir(string mensaje)
    {
        if (escribiendo != null)
        {
            StopCoroutine(escribiendo);
        }

        escribiendo = StartCoroutine(EscribirLetras(mensaje));
    }

    private IEnumerator EscribirLetras(string mensaje)
    {
        texto.text = "";
        int contador = 0;

        for (int i = 0; i < mensaje.Length; i++)
        {
            texto.text += mensaje[i];
            ColocarIcono();                        

            if (char.IsWhiteSpace(mensaje[i]) == false)
            {
                contador++;

                if (contador % Mathf.Max(1, cadaCuantasLetras) == 0)
                {
                    SonarLetra();
                }
            }

            yield return new WaitForSecondsRealtime(velocidad);
        }

        escribiendo = null;
    }

    private void ColocarIcono()
    {
        if (icono == null)
        {
            return;
        }

        float ancho = Mathf.Min(texto.preferredWidth, texto.rectTransform.rect.width);

        float x = -ancho / 2f - margen;

        icono.anchoredPosition = new Vector2(x, icono.anchoredPosition.y);
    }

    private void SonarLetra()
    {
        if (sonar == false || sonidosLetra == null || sonidosLetra.Length == 0)
        {
            return;
        }

        if (AudioManager.instance == null)
        {
            return;
        }

        AudioClip clip = sonidosLetra[Random.Range(0, sonidosLetra.Length)];

        if (clip != null)
        {
            AudioManager.instance.PlayUISFX(clip);
        }
    }
}