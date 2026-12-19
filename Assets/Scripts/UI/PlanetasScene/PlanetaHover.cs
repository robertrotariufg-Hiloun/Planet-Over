using DG.Tweening;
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
    private string funcion;
    [SerializeField, TextArea(2, 4)]
    private string descripcion;
    [SerializeField]
    private Sprite imagen;

    [Header("Órbita")]
    [SerializeField]
    private PlanetsRotate orbita;

    [Header("Busto")]
    [SerializeField]
    private string nombreBusto;
    [SerializeField]
    private float duracionPop = 0.25f;

    private GameObject busto;
    private Vector3 escalaBusto;

    void Awake()
    {
        if (orbita == null)
        {
            orbita = GetComponentInParent<PlanetsRotate>();
        }
        if (string.IsNullOrEmpty(nombreBusto))
        {
            busto = new GameObject("BustoVacio");
            busto.transform.SetParent(transform);
        }
        else
        {
            busto = GameObject.Find(nombreBusto);
        }

        escalaBusto = busto.transform.localScale;
        busto.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData datos)
    {
        panel.Mostrar(nombre, funcion, descripcion, imagen);

        busto.transform.DOKill();
        busto.SetActive(true);
        busto.transform.localScale = Vector3.zero;
        busto.transform.DOScale(escalaBusto, duracionPop).SetEase(Ease.OutBack);

        if (orbita != null)
        {
            orbita.enabled = false;
        }
    }

    public void OnPointerExit(PointerEventData datos)
    {
        panel.Ocultar();

        busto.transform.DOKill();
        busto.transform.DOScale(Vector3.zero, duracionPop * 0.6f).SetEase(Ease.InBack).OnComplete(() => busto.SetActive(false));

        if (orbita != null)
        {
            orbita.enabled = true;
        }
    }

    void OnDisable()
    {
        panel.Ocultar();

        busto.transform.DOKill();
        busto.transform.localScale = escalaBusto;
        busto.SetActive(false);

        if (orbita != null)
        {
            orbita.enabled = true;
        }
    }
}