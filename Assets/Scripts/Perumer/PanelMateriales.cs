using System.Text;
using TMPro;
using UnityEngine;

public class PanelMateriales : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] 
    private TMP_Text texto;
    [SerializeField] 
    private TMP_Text textoColumna2;
    [SerializeField] 
    private Receta pocion;

    [Header("Textos")]
    [SerializeField] 
    private string titulo = "TUS MATERIALES";
    [SerializeField] 
    private Color colorVacio = new Color(0.45f, 0.45f, 0.45f);

    private static readonly TipoRecurso[] tipos =
    {
        TipoRecurso.Piedra,
        TipoRecurso.Comida,
        TipoRecurso.PlantaRoja,
        TipoRecurso.PlantaAzul,
        TipoRecurso.Fluorita,
        TipoRecurso.Sugilita,
        TipoRecurso.FragmentoMetal,
    };

    private static readonly string[] nombres =
    {
        "Piedra", "Comida", "Planta roja", "Planta azul",
        "Fluorita", "Sugilita", "Metal", "Pociones"
    };

    private int[] ultimas = new int[8];
    private bool primeraVez = true;
    private readonly StringBuilder sb = new StringBuilder();

    private void OnEnable()
    {
        primeraVez = true;
        Refrescar();
    }

    private void Update()
    {
        Refrescar();
    }

    private void Refrescar()
    {
        if (texto == null) return;

        GameManager gm = GameManager.Instance;
        bool cambio = primeraVez;

        for (int i = 0; i < nombres.Length; i++)
        {
            int cantidad = 0;
            if (gm != null)
                cantidad = i < tipos.Length ? gm.GetResourceAmount(tipos[i]) : ContarPociones(gm);

            if (cantidad != ultimas[i])
            {
                ultimas[i] = cantidad;
                cambio = true;
            }
        }

        if (!cambio) return;
        primeraVez = false;

        if (textoColumna2 != null)
        {
            int mitad = nombres.Length / 2;
            texto.text = Construir(0, mitad, null);
            textoColumna2.text = Construir(mitad, nombres.Length, null);
        }
        else
        {
            texto.text = Construir(0, nombres.Length, titulo);
        }
    }

    private string Construir(int desde, int hasta, string cabecera)
    {
        string gris = ColorUtility.ToHtmlStringRGB(colorVacio);
        sb.Clear();

        if (!string.IsNullOrEmpty(cabecera))
            sb.Append(cabecera).Append('\n');

        for (int i = desde; i < hasta; i++)
        {
            if (i > desde) sb.Append('\n');
            if (ultimas[i] == 0) sb.Append("<color=#").Append(gris).Append('>');
            sb.Append(nombres[i]).Append(": ").Append(ultimas[i]);
            if (ultimas[i] == 0) sb.Append("</color>");
        }

        return sb.ToString();
    }

    private int ContarPociones(GameManager gm)
    {
        if (pocion == null || gm.Data == null || gm.Data.inventarioUsuario == null) return 0;

        int n = 0;
        foreach (var r in gm.Data.inventarioUsuario)
            if (r == pocion) n++;
        return n;
    }
}