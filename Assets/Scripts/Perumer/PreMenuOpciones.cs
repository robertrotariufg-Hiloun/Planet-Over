using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class PreMenuOpciones : MonoBehaviour
{
    [SerializeField] 
    private TMP_Text[] opciones;
    [SerializeField] 
    private RectTransform cursor;
    [SerializeField] 
    private Color colorNormal = Color.white;
    [SerializeField] 
    private Color colorSeleccion = new Color(1f, 0.9f, 0.2f);

    public event Action<int> AlElegir;

    private int indice;
    private bool activo;
    private Vector2 ultimoRaton;

    private void Awake() => SetVisible(false);

    private void Update()
    {
        if (!activo) return;

        if (EntradaDialogo.Arriba()) Seleccionar((indice - 1 + opciones.Length) % opciones.Length);
        if (EntradaDialogo.Abajo()) Seleccionar((indice + 1) % opciones.Length);

        Vector2 raton = EntradaDialogo.PosicionRaton();
        int bajoRaton = OpcionBajo(raton);

        // el ratón solo cambia la selección cuando se mueve
        if (raton != ultimoRaton && bajoRaton >= 0) Seleccionar(bajoRaton);
        ultimoRaton = raton;

        if (EntradaDialogo.ClicRaton() && bajoRaton >= 0)
        {
            Seleccionar(bajoRaton);
            Confirmar();
        }
        else if (EntradaDialogo.AceptarTeclado())
        {
            Confirmar();
        }
    }

    public void Mostrar()
    {
        SetVisible(true);
        Seleccionar(indice);
        StopAllCoroutines();
        StartCoroutine(ActivarTrasUnFrame());
    }

    public void Ocultar()
    {
        StopAllCoroutines();
        activo = false;
        SetVisible(false);
    }

    // espera un frame para no recoger la pulsación que acaba de cerrar un texto
    private IEnumerator ActivarTrasUnFrame()
    {
        yield return null;
        activo = true;
    }

    private void Confirmar()
    {
        activo = false;
        AlElegir?.Invoke(indice);
    }

    private void Seleccionar(int i)
    {
        indice = i;

        for (int k = 0; k < opciones.Length; k++)
            opciones[k].color = k == i ? colorSeleccion : colorNormal;

        if (cursor != null)
        {
            Vector2 p = cursor.anchoredPosition;
            p.y = opciones[i].rectTransform.anchoredPosition.y;
            cursor.anchoredPosition = p;
        }
    }

    private int OpcionBajo(Vector2 pantalla)
    {
        for (int k = 0; k < opciones.Length; k++)
            if (RectTransformUtility.RectangleContainsScreenPoint(opciones[k].rectTransform, pantalla, null))
                return k;
        return -1;
    }

    private void SetVisible(bool visible)
    {
        foreach (var o in opciones) o.gameObject.SetActive(visible);
        if (cursor != null) cursor.gameObject.SetActive(visible);
    }
}