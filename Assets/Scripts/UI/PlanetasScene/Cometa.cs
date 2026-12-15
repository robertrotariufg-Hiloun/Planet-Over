using UnityEngine;


public class Cometa : MonoBehaviour
{
    private Vector2 direccion;     // hacia dónde va
    private float velocidad;       // píxeles por segundo
    private Rect zona;             // la pantalla
    private RectTransform rt;

    private const float MARGEN = 200f;   // cuánto se puede alejar antes de borrarse

    // Lo llama el generador justo al crear el cometa
    public void Iniciar(Vector2 nuevaDireccion, float nuevaVelocidad, Rect nuevaZona)
    {
        rt = (RectTransform)transform;
        direccion = nuevaDireccion;
        velocidad = nuevaVelocidad;
        zona = nuevaZona;
    }

    void Update()
    {
        if (rt == null)
        {
            return;
        }

        // 1. Mover el cometa
        rt.anchoredPosition += direccion * velocidad * Time.deltaTime;

        // 2. Si ya está lejos de la pantalla, borrarlo
        Vector2 pos = rt.anchoredPosition;

        bool fuera = pos.x < zona.xMin - MARGEN || pos.x > zona.xMax + MARGEN
                  || pos.y < zona.yMin - MARGEN || pos.y > zona.yMax + MARGEN;

        if (fuera)
        {
            Destroy(gameObject);
        }
    }
}