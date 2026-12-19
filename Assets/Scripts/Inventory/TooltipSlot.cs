using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TooltipSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private GameObject tooltip;                   
    [SerializeField]
    private Text tooltipText;                    
    [SerializeField]
    private Vector2 offset = new Vector2(0, 40);

    private LevelManager levelManager;
    private int indice = -1;
    private bool mostrando;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
        tooltip.SetActive(false);                                  

        for (int i = 0; i < levelManager.imageInventory.Length; i++)
        {
            if (levelManager.imageInventory[i] == gameObject)
            {
                indice = i;
                break;
            }
        }

        Canvas canvas = GetComponentInParent<Canvas>().rootCanvas;
        tooltip.transform.SetParent(canvas.transform, true);       
    }

    void Update()
    {
        if (mostrando == true)
        {
            tooltip.transform.position = (Vector2)Input.mousePosition + offset;   
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        tooltipText.text = levelManager.GetResourceNameByIndex(indice);
        tooltip.SetActive(true);                                 
        tooltip.transform.SetAsLastSibling();                  
        mostrando = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltip.SetActive(false);                              
        mostrando = false;
    }

    void OnDisable()
    {
        if (mostrando == true && tooltip != null)
        {
            tooltip.SetActive(false);                            
            mostrando = false;
        }
    }
}
