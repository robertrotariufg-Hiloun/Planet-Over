using UnityEngine;
using UnityEngine.EventSystems;


public class PlanetaHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Panel")]
    [SerializeField]
    private PanelPlanetas panel;

    [Header("Datos")]
    [SerializeField]
    private string nombre;
    [SerializeField]
    private string funcion;               // texto corto, por ejemplo: Explorar y recolectar
    [SerializeField, TextArea(2, 4)]
    private string descripcion;
    [SerializeField]
    private Sprite imagen;

    [Header("Órbita")]
    [SerializeField]
    private PlanetsRotate orbita;                // si lo dejas vacío lo busca solo; la nave no tiene

    void Awake()
    {
        if (orbita == null)
        {
            orbita = GetComponentInParent<PlanetsRotate>();
        }
    }

    public void OnPointerEnter(PointerEventData datos)
    {
        if (panel == null)
        {
            Debug.LogWarning(name + ": falta arrastrar el PanelPlaneta.", this);
            return;
        }

        panel.Mostrar(nombre, funcion, descripcion, imagen);

        // Parar el planeta (al desactivar el script se queda donde está)
        if (orbita != null)
        {
            orbita.enabled = false;
        }
    }

    public void OnPointerExit(PointerEventData datos)
    {
        if (panel != null)
        {
            panel.Ocultar();
        }

        // Que siga girando desde el mismo punto
        if (orbita != null)
        {
            orbita.enabled = true;
        }
    }

    // Si el botón se desactiva con el ratón encima, no dejar nada colgado
    void OnDisable()
    {
        if (panel != null)
        {
            panel.Ocultar();
        }

        if (orbita != null)
        {
            orbita.enabled = true;
        }
    }
}