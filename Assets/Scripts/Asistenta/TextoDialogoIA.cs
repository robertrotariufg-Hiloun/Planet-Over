using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TextoDialogoIA : MonoBehaviour
{
    [SerializeField]
    private float velocidad = 0.04f;    

    private Text texto;
    private Coroutine escribiendo;

    void Awake()
    {
        texto = GetComponent<Text>();
    }

    // Escribe el mensaje letra a letra
    public void Escribir(string mensaje)
    {
        // Si estaba escribiendo otra frase, la corta
        if (escribiendo != null)
        {
            StopCoroutine(escribiendo);
        }

        escribiendo = StartCoroutine(EscribirLetras(mensaje));
    }

    private IEnumerator EscribirLetras(string mensaje)
    {
        texto.text = "";

        for (int i = 0; i < mensaje.Length; i++)
        {
            texto.text += mensaje[i];                         
            yield return new WaitForSecondsRealtime(velocidad);
        }

        escribiendo = null;
    }
}
