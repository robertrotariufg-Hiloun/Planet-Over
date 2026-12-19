using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Ponlo en un boton, un toggle o un desplegable: suena un sonido de interfaz al usarlo
public class SonidoUI : MonoBehaviour
{
    [SerializeField] private AudioClip sonido;   // el sonido que sonara

    private void Awake()
    {
        Button boton = GetComponent<Button>();
        Toggle toggle = GetComponent<Toggle>();
        TMP_Dropdown desplegable = GetComponent<TMP_Dropdown>();

        if (boton != null)
        {
            boton.onClick.AddListener(Sonar);                           // al hacer click
        }
        else if (toggle != null)
        {
            toggle.onValueChanged.AddListener(_ => Sonar());            // al marcar / desmarcar
        }
        else if (desplegable != null)
        {
            desplegable.onValueChanged.AddListener(_ => Sonar());       // al elegir una opcion
        }
    }

    private void Sonar()
    {
        if (sonido == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(sonido);
    }
}