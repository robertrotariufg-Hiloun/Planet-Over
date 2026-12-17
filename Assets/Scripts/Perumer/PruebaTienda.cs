using System.Collections.Generic;
using UnityEngine;

// SOLO PARA PROBAR LA TIENDA (borrar cuando ya no haga falta)
// Si abres la escena de la tienda sola no hay GameManager: este script crea uno falso
// con recursos de regalo y el dia que elijas. Si vienes del juego no hace nada.
public class PruebaTienda : MonoBehaviour
{
    [Header("Prueba")]
    [SerializeField] private int dia = 2;               // 2, 4, 6, 8, 10 = visitas 1, 2, 3, 4, 5
    [SerializeField] private int recursosIniciales = 10;

    [Header("Teclas")]
    [SerializeField] private KeyCode teclaMasRecursos = KeyCode.R;   // +10 de cada recurso
    [SerializeField] private KeyCode teclaVerInventario = KeyCode.P; // escribe el inventario en la Consola

    void Awake()
    {
        // 1. Si ya hay GameManager (vienes del juego) no hacemos nada
        if (GameManager.Instance != null) return;

        // 2. Creamos los datos con todos los recursos (la pocion no cuenta como recurso)
        GameData datos = new GameData();
        datos.inventarioUsuario = new List<Receta>();
        datos.recursos = new Recursos[]
        {
            Crear(TipoRecurso.PlantaRoja),
            Crear(TipoRecurso.FragmentoMetal),
            Crear(TipoRecurso.Piedra),
            Crear(TipoRecurso.PlantaAzul),
            Crear(TipoRecurso.Fluorita),
            Crear(TipoRecurso.Mineral),
            Crear(TipoRecurso.Comida),
        };

        // 3. Creamos el GameManager y avanzamos hasta el dia elegido
        GameManager gm = GameManager.GetOrCreate(datos);
        while (gm.CurrentDay < dia) gm.SleepNextDay();

        Debug.Log("PruebaTienda: GameManager falso creado. Dia " + gm.CurrentDay);
    }

    Recursos Crear(TipoRecurso tipo)
    {
        Recursos r = new Recursos();
        r.tipo = tipo;
        r.cantidad = recursosIniciales;
        return r;
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        // R = mas recursos
        if (Input.GetKeyDown(teclaMasRecursos))
        {
            foreach (TipoRecurso t in System.Enum.GetValues(typeof(TipoRecurso)))
                if (t != TipoRecurso.Pocion) GameManager.Instance.AddResource(t, 10);

            Debug.Log("PruebaTienda: +10 de cada recurso");
        }

        // P = ver inventario
        if (Input.GetKeyDown(teclaVerInventario)) VerInventario();
    }

    void VerInventario()
    {
        GameManager gm = GameManager.Instance;
        string texto = "INVENTARIO (dia " + gm.CurrentDay + ")\n";

        foreach (Recursos r in gm.Data.recursos)
            texto += r.tipo + ": " + r.cantidad + "\n";

        texto += "Pociones: " + gm.Data.inventarioUsuario.Count;
        Debug.Log(texto);
    }
}