using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemResumen : MonoBehaviour
{
    [SerializeField] private Image icono;
    [SerializeField] private TMP_Text nombreText;
    [SerializeField] private TMP_Text cantidadText;

    public void Setup(Sprite sprite, string nombre, int cantidad)
    {
        icono.sprite = sprite;
        nombreText.text = nombre;
        cantidadText.text = "x" + cantidad;
    }
}
