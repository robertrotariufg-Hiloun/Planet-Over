using System.Collections;
using TMPro;
using UnityEngine;

public class IntercambioMercader : MonoBehaviour
{
    public enum Item
    {
        Piedra, Comida, PlantaRoja, PlantaAzul, PlantaCualquiera,
        PolvoMetal, Fluorita, Sugilita, Pocion
    }

    [System.Serializable]
    public class Oferta
    {
        public Item pides;
        public int cantidadPides = 1;
        public Item pides2;
        public int cantidadPides2 = 0;
        public Item recibes;
        public int cantidadRecibes = 1;
    }

    [System.Serializable]
    public class ListaOfertas
    {
        public string nombre;
        public Oferta[] ofertas;
    }

    [Header("Referencias")]
    [SerializeField] private TiendaMercader tienda;
    [SerializeField] private GestorDialogo dialogo;
    [SerializeField] private PreMenuOpciones menuOfertas;
    [SerializeField] private TMP_Text[] lineas;
    [SerializeField] private GameObject panelMateriales;

    [Header("Cartel del mercader")]
    [SerializeField] private Animator animatorMercader;
    [SerializeField] private string parametroCartel = "CartelAbierto";
    [SerializeField] private float duracionSacar = 1f;
    [SerializeField] private float duracionGuardar = 1f;

    [Header("Pocion (la Receta de tipo Curacion)")]
    [SerializeField] private Receta pocion;

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoHecho;
    [SerializeField] private AudioClip sonidoFallo;

    [Header("Textos")]
    [SerializeField, TextArea(1, 3)] private string preguntaOfertas = "* ¿Qué quieres cambiar?";
    [SerializeField, TextArea(1, 3)] private string textoMasOfertas = "* ¿Algo más?";
    [SerializeField, TextArea(1, 3)] private string textoVolver = "Volver";
    [SerializeField]
    private string[] tratoHecho =
    {
        "* ¡Trato hecho!",
        "* Un placer hacer negocios.",
        "* Buen cambio, viajero.",
    };

    [Header("Ofertas por visita")]
    [SerializeField]
    private ListaOfertas[] listasOfertas = OfertasEquilibradas();

    public static ListaOfertas[] OfertasEquilibradas()
    {
        return new[]
        {
            new ListaOfertas { nombre = "Visita 1 (basicas)", ofertas = new[]
            {
                O(Item.Piedra, 5, Item.PlantaRoja, 2),
                O(Item.Comida, 5, Item.PlantaAzul, 2),
                O(Item.Piedra, 4, Item.Comida, 3),
            }},
            new ListaOfertas { nombre = "Visita 2 (fluorita)", ofertas = new[]
            {
                O(Item.PlantaRoja, 2, Item.Fluorita, 1),
                O(Item.Comida, 4, Item.Fluorita, 1),
                O(Item.Piedra, 4, Item.Fluorita, 1),
            }},
            new ListaOfertas { nombre = "Visita 3 (sugilita)", ofertas = new[]
            {
                O(Item.Piedra, 5, Item.Sugilita, 1),
                O2(Item.PlantaAzul, 1, Item.Fluorita, 1, Item.Sugilita, 1),
                O2(Item.Comida, 3, Item.PlantaRoja, 1, Item.Sugilita, 1),
            }},
            new ListaOfertas { nombre = "Visita 4 (pociones)", ofertas = new[]
            {
                O2(Item.Fluorita, 3, Item.Piedra, 1, Item.Pocion, 1),
                O2(Item.Sugilita, 2, Item.PlantaAzul, 1, Item.Pocion, 1),
                O2(Item.PlantaRoja, 4, Item.Comida, 2, Item.Pocion, 1),
            }},
            new ListaOfertas { nombre = "Visita 5 (metal)", ofertas = new[]
            {
                O2(Item.Fluorita, 3, Item.Sugilita, 1, Item.PolvoMetal, 1),
                O2(Item.PlantaRoja, 5, Item.Comida, 3, Item.PolvoMetal, 1),
                O(Item.PolvoMetal, 1, Item.Sugilita, 2),
            }},
        };
    }

    [ContextMenu("Cargar ofertas equilibradas")]
    void CargarOfertasEquilibradas()
    {
        listasOfertas = OfertasEquilibradas();
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    bool activo;

    static Oferta O(Item pides, int cp, Item recibes, int cr)
    {
        return new Oferta { pides = pides, cantidadPides = cp, recibes = recibes, cantidadRecibes = cr };
    }

    static Oferta O2(Item pides, int cp, Item pides2, int cp2, Item recibes, int cr)
    {
        return new Oferta { pides = pides, cantidadPides = cp, pides2 = pides2, cantidadPides2 = cp2, recibes = recibes, cantidadRecibes = cr };
    }

    void OnEnable() { if (menuOfertas != null) menuOfertas.AlElegir += AlElegir; }
    void OnDisable()
    {
        if (menuOfertas != null) menuOfertas.AlElegir -= AlElegir;
        MostrarMateriales(false);
    }

    public void Empezar()
    {
        if (lineas == null || lineas.Length < 2)
        {
            Debug.LogWarning("IntercambioMercader: faltan las lineas del menu de ofertas.", this);
            tienda.VolverAlMenu();
            return;
        }

        activo = true;
        MostrarMateriales(true);
        StopAllCoroutines();
        StartCoroutine(AbrirCartel());
    }

    IEnumerator AbrirCartel()
    {
        PonerCartel(true);
        yield return new WaitForSeconds(duracionSacar);
        yield return MostrarOfertas(preguntaOfertas);
    }

    IEnumerator CerrarCartel()
    {
        PonerCartel(false);
        yield return new WaitForSeconds(duracionGuardar);
    }

    IEnumerator MostrarOfertas(string frase)
    {
        yield return null;

        Oferta[] ofertas = OfertasDeHoy();
        int ultima = lineas.Length - 1;

        for (int i = 0; i < ultima; i++)
            lineas[i].text = (ofertas != null && i < ofertas.Length) ? TextoOferta(ofertas[i]) : "-";

        lineas[ultima].text = textoVolver;

        dialogo.Mostrar(frase);
        while (dialogo.Escribiendo) yield return null;
        menuOfertas.Mostrar();
    }

    void AlElegir(int i)
    {
        if (!activo) return;
        StartCoroutine(Elegir(i));
    }

    IEnumerator Elegir(int i)
    {
        menuOfertas.Ocultar();
        yield return null;

        if (i == lineas.Length - 1)
        {
            activo = false;
            MostrarMateriales(false);
            yield return CerrarCartel();
            tienda.VolverAlMenu();
            yield break;
        }

        Oferta[] ofertas = OfertasDeHoy();
        if (ofertas == null || i >= ofertas.Length)
        {
            yield return MostrarOfertas(preguntaOfertas);
            yield break;
        }

        Oferta o = ofertas[i];
        string frase;

        int faltan1 = Mathf.Max(0, o.cantidadPides - Cantidad(o.pides));
        int faltan2 = o.cantidadPides2 > 0 ? Mathf.Max(0, o.cantidadPides2 - Cantidad(o.pides2)) : 0;

        if (o.recibes == Item.Pocion && pocion == null)
        {
            Debug.LogWarning("IntercambioMercader: falta arrastrar la Receta de la pocion.", this);
            frase = "* (Falta la Receta de la pocion en el Inspector.)";
        }
        else if (faltan1 == 0 && faltan2 == 0)
        {
            Quitar(o.pides, o.cantidadPides);
            if (o.cantidadPides2 > 0) Quitar(o.pides2, o.cantidadPides2);
            Dar(o.recibes, o.cantidadRecibes);
            Sonar(sonidoHecho);
            frase = tratoHecho[Random.Range(0, tratoHecho.Length)];
        }
        else
        {
            string falta = faltan1 > 0 ? faltan1 + " " + Nombre(o.pides, faltan1)
                                       : faltan2 + " " + Nombre(o.pides2, faltan2);
            frase = "* Te faltan " + falta + ".\n* Vuelve cuando los tengas.";
            Sonar(sonidoFallo);
        }

        dialogo.Mostrar(frase);
        while (dialogo.Escribiendo) yield return null;
        yield return null;
        while (!EntradaDialogo.Aceptar()) yield return null;

        yield return MostrarOfertas(textoMasOfertas);
    }

    void PonerCartel(bool abierto)
    {
        if (animatorMercader != null) animatorMercader.SetBool(parametroCartel, abierto);
    }

    void MostrarMateriales(bool mostrar)
    {
        if (panelMateriales != null) panelMateriales.SetActive(mostrar);
    }

    void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }

    Oferta[] OfertasDeHoy()
    {
        if (listasOfertas == null || listasOfertas.Length == 0) return null;

        int dia = GameManager.Instance != null ? GameManager.Instance.CurrentDay : 2;
        int visita = Mathf.Max(0, dia / 2 - 1);
        return listasOfertas[visita % listasOfertas.Length].ofertas;
    }

    TipoRecurso Tipo(Item item)
    {
        switch (item)
        {
            case Item.Piedra: return TipoRecurso.Piedra;
            case Item.Comida: return TipoRecurso.Comida;
            case Item.PlantaRoja: return TipoRecurso.PlantaRoja;
            case Item.PlantaAzul: return TipoRecurso.PlantaAzul;
            case Item.PolvoMetal: return TipoRecurso.FragmentoMetal;
            case Item.Fluorita: return TipoRecurso.Fluorita;
            case Item.Sugilita: return TipoRecurso.Sugilita;
            default: return TipoRecurso.PlantaRoja;
        }
    }

    int Cantidad(Item item)
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return 0;

        if (item == Item.Pocion) return 0;
        if (item == Item.PlantaCualquiera)
            return gm.GetResourceAmount(TipoRecurso.PlantaRoja) + gm.GetResourceAmount(TipoRecurso.PlantaAzul);

        return gm.GetResourceAmount(Tipo(item));
    }

    void Quitar(Item item, int cantidad)
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        if (item == Item.PlantaCualquiera)
        {
            int rojas = Mathf.Min(cantidad, gm.GetResourceAmount(TipoRecurso.PlantaRoja));
            gm.AddResource(TipoRecurso.PlantaRoja, -rojas);
            gm.AddResource(TipoRecurso.PlantaAzul, -(cantidad - rojas));
        }
        else
        {
            gm.AddResource(Tipo(item), -cantidad);
        }
    }

    void Dar(Item item, int cantidad)
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        if (item == Item.Pocion)
        {
            if (pocion == null || gm.Data == null)
            {
                Debug.LogWarning("IntercambioMercader: falta la Receta de la pocion.", this);
                return;
            }
            for (int k = 0; k < cantidad; k++) gm.Data.inventarioUsuario.Add(pocion);
        }
        else
        {
            gm.AddResource(Tipo(item), cantidad);
        }
    }

    string TextoOferta(Oferta o)
    {
        string coste = o.cantidadPides + " " + Nombre(o.pides, o.cantidadPides);
        if (o.cantidadPides2 > 0) coste += " + " + o.cantidadPides2 + " " + Nombre(o.pides2, o.cantidadPides2);

        return coste + " > " + o.cantidadRecibes + " " + Nombre(o.recibes, o.cantidadRecibes);
    }

    string Nombre(Item item, int n)
    {
        bool uno = n == 1;
        switch (item)
        {
            case Item.Piedra: return uno ? "Piedra" : "Piedras";
            case Item.Comida: return uno ? "Comida" : "Comidas";
            case Item.PlantaRoja: return uno ? "Planta roja" : "Plantas rojas";
            case Item.PlantaAzul: return uno ? "Planta azul" : "Plantas azules";
            case Item.PlantaCualquiera: return uno ? "Planta" : "Plantas";
            case Item.PolvoMetal: return "Metal";
            case Item.Fluorita: return uno ? "Fluorita" : "Fluoritas";
            case Item.Sugilita: return uno ? "Sugilita" : "Sugilitas";
            default: return uno ? "Pocion" : "Pociones";
        }
    }
}