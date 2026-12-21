using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemResumen : MonoBehaviour
{
    [SerializeField] private Image icono;
    [SerializeField] private TMP_Text nombreText;
    [SerializeField] private TMP_Text cantidadText;
    [SerializeField] private Color colorGanado = new Color(0.33f, 0.87f, 0.47f);
    [SerializeField] private Color colorPerdido = new Color(1f, 0.33f, 0.33f);

    public void Setup(Sprite sprite, string nombre, int cantidad, bool ganado)
    {
        icono.sprite = sprite;
        nombreText.text = nombre;
        cantidadText.text = "x" + cantidad;
        cantidadText.color = ganado ? colorGanado : colorPerdido;
    }
}