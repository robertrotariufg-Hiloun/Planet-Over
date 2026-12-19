using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class TiendaMercader : MonoBehaviour
{
    [System.Serializable]
    public class Conversacion
    {
        [TextArea(2, 5)] public string[] paginas;
    }

    [Header("Referencias")]
    [SerializeField]
    private GestorDialogo dialogo;
    [SerializeField]
    private PreMenuOpciones menu;

    [Header("Textos")]
    [SerializeField, TextArea(2, 5)]
    private string saludo = "* ¡Eh, viajero! Bienvenido a mi puesto.\n* Mercancía de mil mundos.";
    [SerializeField, TextArea(2, 5)]
    private string preguntaMenu = "* ¿Algo más?";
    [SerializeField, TextArea(2, 5)]
    private string textoIntercambio = "* (Aquí irá el intercambio.)";
    [SerializeField, TextArea(2, 5)]
    private string despedida = "* ¡Buen viaje, viajero!";

    [SerializeField]
    private Conversacion[] conversaciones =
    {
        new Conversacion { paginas = new[] { "* Llevo veinte años viajando de planeta en planeta.", "* Cada mundo guarda algo que vale la pena vender." } },
        new Conversacion { paginas = new[] { "* La nave aguanta de milagro, como yo.", "* Pero mientras queden estrellas, seguiré." } },
    };

    [Header("Salida")]
    [SerializeField] private string escenaNave;

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoEntrar;
    [SerializeField] private AudioClip sonidoSalir;

    [Header("Enlace para el intercambio (siguiente paso)")]
    public UnityEvent alIntercambiar;

    private int siguienteConversacion;

    private void OnEnable() => menu.AlElegir += AlElegirOpcion;
    private void OnDisable() => menu.AlElegir -= AlElegirOpcion;

    private IEnumerator Start()
    {
        Sonar(sonidoEntrar);
        menu.Ocultar();
        dialogo.Mostrar(saludo);
        yield return EsperarFinTexto();
        menu.Mostrar();
    }

    private void AlElegirOpcion(int opcion) => StartCoroutine(Ejecutar(opcion));

    private IEnumerator Ejecutar(int opcion)
    {
        menu.Ocultar();

        switch (opcion)
        {
            case 0:
                yield return Hablar();
                break;
            case 1:
                if (alIntercambiar.GetPersistentEventCount() > 0)
                {
                    alIntercambiar.Invoke();
                    yield break;
                }
                dialogo.Mostrar(textoIntercambio);
                yield return EsperarFinTexto();
                yield return EsperarAceptar();
                break;
            case 2:
                yield return Salir();
                yield break;
        }

        VolverAlMenu();
    }

    public void VolverAlMenu() => StartCoroutine(MostrarMenu());

    private IEnumerator MostrarMenu()
    {
        dialogo.Mostrar(preguntaMenu);
        yield return EsperarFinTexto();
        menu.Mostrar();
    }

    private IEnumerator Hablar()
    {
        if (conversaciones == null || conversaciones.Length == 0) yield break;

        Conversacion c = conversaciones[siguienteConversacion];
        siguienteConversacion = (siguienteConversacion + 1) % conversaciones.Length;

        foreach (string pagina in c.paginas)
        {
            dialogo.Mostrar(pagina);
            yield return EsperarFinTexto();
            yield return EsperarAceptar();
        }
    }

    private IEnumerator Salir()
    {
        dialogo.Mostrar(despedida);
        yield return EsperarFinTexto();
        yield return EsperarAceptar();

        Sonar(sonidoSalir);

        if (string.IsNullOrEmpty(escenaNave))
            Debug.LogWarning("Falta el nombre de la escena de la nave.", this);
        else
            SceneFader.LoadScene(escenaNave);
    }

    private IEnumerator EsperarFinTexto()
    {
        while (dialogo.Escribiendo) yield return null;
    }

    private IEnumerator EsperarAceptar()
    {
        yield return null;
        while (!EntradaDialogo.Aceptar()) yield return null;
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }
}