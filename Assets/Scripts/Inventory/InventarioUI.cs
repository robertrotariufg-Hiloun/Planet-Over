using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InventarioUI : MonoBehaviour
{
    [Serializable]
    public class SlotCrafteo
    {
        public Button boton;
        public Receta recetaActual;
        public Text etiqueta;
    }

    [Header("Panel de crafteo")]
    public GameObject panelCrafteo;
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private Animator fondoNegro;

    [Header("UI del player")]
    [SerializeField]
    private CanvasGroup uiPlayer;

    [Header("Info del item seleccionado")]
    public Image imagenItem;
    public Text nombreText;
    public Text descripcionText;
    public Text costeText;
    public Button craftButton;
    public Text nombreBoton;

    [Header("Botones (qué puedes craftear)")]
    [SerializeField]
    private SlotCrafteo arma;
    [SerializeField]
    private SlotCrafteo armadura;
    [SerializeField]
    private SlotCrafteo curacion;
    [SerializeField]
    private SlotCrafteo vidaMaxima;
    [SerializeField]
    private SlotCrafteo propulsores;

    private SlotCrafteo seleccionado;
    private CraftingManager craftingManager;
    private bool enZonaCrafteo;

    [Header("Sonidos")]
    [SerializeField]
    private AudioClip sonidoAbrir;
    [SerializeField]
    private AudioClip sonidoCerrar;

    private GameObject canvasInteract;

    void Start()
    {
        craftingManager = FindObjectOfType<CraftingManager>();
        animator.SetBool("Closed", true);
        fondoNegro.SetBool("Closed", true);
        panelCrafteo.SetActive(false);
        canvasInteract = GameObject.Find("InteractableObjects/ZonaCrafteo/CanvasInteract");
        canvasInteract.SetActive(false);

        arma.boton.onClick.AddListener(delegate { MostrarInfo(arma); });
        armadura.boton.onClick.AddListener(delegate { MostrarInfo(armadura); });
        curacion.boton.onClick.AddListener(delegate { MostrarInfo(curacion); });
        vidaMaxima.boton.onClick.AddListener(delegate { MostrarInfo(vidaMaxima); });
        propulsores.boton.onClick.AddListener(delegate { MostrarInfo(propulsores); });

        CargarProgreso();

        RefrescarSlot(arma);
        RefrescarSlot(armadura);
        RefrescarSlot(curacion);
        RefrescarSlot(vidaMaxima);
        RefrescarSlot(propulsores);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.PropulsoresCrafteados)
        {
            if (EstaAbierto() == true)
            {
                Cerrar();
            }
            return;
        }

        if (enZonaCrafteo == true && Input.GetKeyDown(KeyCode.E))
        {
            if (EstaAbierto() == true)
            {
                Cerrar();
            }
            else
            {
                Abrir();
            }
        }
    }

    private bool EstaAbierto()
    {
        return animator.GetBool("Closed") == false;
    }

    private void Abrir()
    {
        StopAllCoroutines();
        Sonar(sonidoAbrir);
        animator.SetBool("Closed", false);
        fondoNegro.SetBool("Closed", false);
        MostrarUIPlayer(false);
        canvasInteract.SetActive(false);
    }

    private void Cerrar()
    {
        Sonar(sonidoCerrar);
        animator.SetBool("Closed", true);
        fondoNegro.SetBool("Closed", true);
        StartCoroutine(TiempoClose());
        MostrarUIPlayer(true);
        canvasInteract.SetActive(enZonaCrafteo);
    }

    public void EntrarZonaCrafteo()
    {
        enZonaCrafteo = true;
        canvasInteract.SetActive(true);
    }

    public void SalirZonaCrafteo()
    {
        enZonaCrafteo = false;
        canvasInteract.SetActive(false);

        if (EstaAbierto() == true)
        {
            Cerrar();
        }
    }

    public IEnumerator TiempoClose()
    {
        yield return new WaitForSeconds(2f);
        panelCrafteo.SetActive(false);
    }

    public void MostrarInfo(SlotCrafteo slot)
    {
        Receta receta = slot.recetaActual;
        if (receta == null)
        {
            return;
        }

        seleccionado = slot;
        nombreBoton.text = "CRAFT";
        craftButton.interactable = true;
        craftingManager.errorText.SetActive(false);
        panelCrafteo.SetActive(true);

        nombreText.text = receta.itemName;
        descripcionText.text = receta.description;
        if (imagenItem != null)
        {
            imagenItem.sprite = receta.objectImage;
        }

        string coste = "";
        if (receta.redPlant > 0)
        {
            coste += "x" + receta.redPlant + " Planta Roja\n";
        }
        if (receta.bluePlant > 0)
        {
            coste += "x" + receta.bluePlant + " Planta Azul\n";
        }
        if (receta.metal > 0)
        {
            coste += "x" + receta.metal + " Fragmentos de metal\n";
        }
        if (receta.stone > 0)
        {
            coste += "x" + receta.stone + " Piedra\n";
        }
        if (receta.fluorita > 0)
        {
            coste += "x" + receta.fluorita + " Fluorita\n";
        }
        if (receta.sugilita > 0)
        {
            coste += "x" + receta.sugilita + " Sugilita\n";
        }
        costeText.text = coste;
    }
    public void Craftear()
    {
        if (seleccionado == null || seleccionado.recetaActual == null)
        {
            return;
        }

        Receta receta = seleccionado.recetaActual;
        bool crafteoExitoso = craftingManager.Craft(receta);
        if (crafteoExitoso == false)
        {
            return;
        }

        if (receta.siguienteNivel != null)
        {
            seleccionado.recetaActual = receta.siguienteNivel;
            RefrescarSlot(seleccionado);
            MostrarInfo(seleccionado);
        }
        else if (receta.tipo == TipoCrafteo.MejoraArma || receta.tipo == TipoCrafteo.MejoraArmadura
                 || receta.tipo == TipoCrafteo.VidaMaxima || receta.tipo == TipoCrafteo.Propulsores)
        {
            nombreBoton.text = "MAX LVL";
            craftButton.interactable = false;
            seleccionado.boton.interactable = false;
        }
    }
    private void RefrescarSlot(SlotCrafteo slot)
    {
        if (slot.recetaActual == null)
        {
            return;
        }
        if (slot.etiqueta != null)
        {
            slot.etiqueta.text = slot.recetaActual.itemName;
        }
    }

    private void CargarProgreso()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null)
        {
            return;
        }

        if (gm.ArmaActual != null)
        {
            AvanzarSlot(arma, gm.ArmaActual);
        }

        if (gm.ArmaduraActual != null)
        {
            AvanzarSlot(armadura, gm.ArmaduraActual);
        }

        if (gm.ExtraMaxLife > 0)
        {
            vidaMaxima.boton.interactable = false;
        }

        if (gm.PropulsoresCrafteados)
        {
            propulsores.boton.interactable = false;
        }
    }

    private void AvanzarSlot(SlotCrafteo slot, Receta crafteada)
    {
        if (crafteada.siguienteNivel != null)
        {
            slot.recetaActual = crafteada.siguienteNivel;
        }
        else
        {
            slot.recetaActual = crafteada;
            slot.boton.interactable = false;
        }
    }
    private void MostrarUIPlayer(bool mostrar)
    {
        if (uiPlayer == null)
        {
            return;
        }

        if (mostrar == true)
        {
            uiPlayer.alpha = 1f;
            uiPlayer.blocksRaycasts = true;
        }
        else
        {
            uiPlayer.alpha = 0f;
            uiPlayer.blocksRaycasts = false;
        }
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null)
        {
            return;
        }
        AudioManager.instance.PlayUISFX(clip);
    }
}