using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;


public class SonidoUI : MonoBehaviour, IPointerClickHandler, IPointerUpHandler
{
    [SerializeField] 
    private AudioClip sonido;          // el sonido que sonara
    [SerializeField] 
    private bool sonarAlAbrir = false; // solo para desplegables

    private Button boton;
    private Toggle toggle;
    private TMP_Dropdown desplegable;
    private Slider slider;

    private void Awake()
    {
        boton = GetComponent<Button>();
        toggle = GetComponent<Toggle>();
        desplegable = GetComponent<TMP_Dropdown>();
        slider = GetComponent<Slider>();

        if (boton != null)
        {
            boton.onClick.AddListener(Sonar);
        }
        else if (toggle != null)
        {
            toggle.onValueChanged.AddListener(_ => Sonar());
        }
        else if (desplegable != null)
        {
            desplegable.onValueChanged.AddListener(_ => Sonar());
        }
        else if (slider == null)
        {
            Debug.LogWarning("[SonidoUI] " + name + ": no tiene Button, Toggle, Dropdown ni Slider.");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (desplegable != null && sonarAlAbrir) Sonar();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (slider != null) Sonar();
    }

    private void Sonar()
    {
        if (sonido == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(sonido);
    }
}