using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class GestorDialogo : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField]
    private TMP_Text texto;
    [SerializeField]
    private AudioSource fuente;
    [SerializeField]
    private AudioClip sonidoLetra;

    [Header("Velocidad")]
    [SerializeField]
    private float segundosPorLetra = 0.035f;
    [SerializeField]
    private float pausaPuntuacion = 0.25f;

    [Header("Prueba")]
    [SerializeField, TextArea(2, 5)]
    private string saludoInicial;

    public UnityEvent alTerminar;
    public bool Escribiendo { get; private set; }

    private Coroutine rutina;

    // NUEVO: si no has arrastrado ninguna fuente, se crea una sola (2D, sin sonar al arrancar)
    private void Awake()
    {
        if (fuente == null)
        {
            fuente = gameObject.AddComponent<AudioSource>();
            fuente.playOnAwake = false;
            fuente.spatialBlend = 0f;
        }
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(saludoInicial))
            Mostrar(saludoInicial);
    }

    private void Update()
    {
        if (Escribiendo && EntradaDialogo.Aceptar())
            Completar();
    }

    public void Mostrar(string mensaje)
    {
        if (rutina != null) StopCoroutine(rutina);
        rutina = StartCoroutine(Escribir(mensaje));
    }

    public void Limpiar()
    {
        if (rutina != null) StopCoroutine(rutina);
        Escribiendo = false;
        texto.text = "";
    }

    private IEnumerator Escribir(string mensaje)
    {
        Escribiendo = true;
        texto.text = mensaje;
        texto.maxVisibleCharacters = 0;
        texto.ForceMeshUpdate();
        int total = texto.textInfo.characterCount;

        for (int i = 1; i <= total; i++)
        {
            texto.maxVisibleCharacters = i;
            char c = texto.textInfo.characterInfo[i - 1].character;

            if (!char.IsWhiteSpace(c) && fuente != null && sonidoLetra != null)
            {
                fuente.pitch = Random.Range(0.92f, 1.08f);   // NUEVO: cada letra suena un poco distinta
                fuente.PlayOneShot(sonidoLetra);
            }

            yield return new WaitForSecondsRealtime(".,!?".IndexOf(c) >= 0 ? pausaPuntuacion : segundosPorLetra);
        }

        Terminar();
    }

    private void Completar()
    {
        if (rutina != null) StopCoroutine(rutina);
        texto.maxVisibleCharacters = int.MaxValue;
        Terminar();
    }

    private void Terminar()
    {
        Escribiendo = false;
        alTerminar?.Invoke();
    }
}