using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Ponlo en un boton, toggle, desplegable o slider: suena un sonido de interfaz al usarlo
//  - Button:     al hacer click
//  - Toggle:     al marcar / desmarcar
//  - Desplegable: al elegir una opcion (y al abrirlo, si marcas "Sonar Al Abrir")
//  - Slider:     al soltarlo
public class SonidoUI : MonoBehaviour, IPointerClickHandler, IPointerUpHandler
{
    [SerializeField] private AudioClip sonido;          // el sonido que sonara
    [SerializeField] private bool sonarAlAbrir = false; // solo para desplegables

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

    // click sobre el desplegable (abrirlo)
    public void OnPointerClick(PointerEventData eventData)
    {
        if (desplegable != null && sonarAlAbrir) Sonar();
    }

    // soltar el slider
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