using UnityEngine;
using UnityEngine.UI;


public class AsistentaUI : MonoBehaviour
{
    [Header("Texto del asistente")]
    [SerializeField]
    private GameObject panelTexto;          // TextoA (con su icono dentro)
    [SerializeField]
    private Text texto;                     // el componente Text de TextoA

    [Header("Asistente (a partir del día 2)")]
    [SerializeField]
    private GameObject asistente;           // IAAsistente (el padre)

    [Header("Mensajes")]
    [SerializeField]
    private string mensajeExpedicion = "VE AL SELECTOR DE PLANETAS PARA INICIAR LA EXPEDICION";
    [SerializeField]
    private string mensajeDescansar = "BUEN TRABAJO. VE A DESCANSAR PARA EMPEZAR UN NUEVO DIA";
    [SerializeField]
    private string mensajeFinal = "YA TIENES LOS PROPULSORES. VE AL VENTANAL PARA IR A SELVARA";

    private string mensajeActual = null;    // lo que está diciendo ahora mismo

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null)
        {
            return;
        }

        // 1. Decidir qué toca decir
        string mensaje = "";

        if (gm.PropulsoresCrafteados == true)
        {
            mensaje = mensajeFinal;             // el final manda sobre todo lo demás
        }
        else if (gm.CurrentDay == 1)
        {
            if (gm.ExpeditionDone == true)
            {
                mensaje = mensajeDescansar;     // ya has vuelto de un planeta
            }
            else
            {
                mensaje = mensajeExpedicion;    // aún no has ido a ninguno
            }
        }
        // Día 2 o más (sin propulsores): mensaje vacío = no dice nada

        // 2. Solo hacer algo si el mensaje ha cambiado
        if (mensaje != mensajeActual)
        {
            mensajeActual = mensaje;
            MostrarMensaje(mensaje);

            // El asistente aparece a partir del día 2
            if (asistente != null)
            {
                asistente.SetActive(gm.CurrentDay >= 2);
            }
        }
    }

    private void MostrarMensaje(string mensaje)
    {
        if (mensaje == "")
        {
            panelTexto.SetActive(false);
            return;
        }

        panelTexto.SetActive(true);
        texto.GetComponent<TextoDialogoIA>().Escribir(mensaje);     // letra a letra
    }
}
