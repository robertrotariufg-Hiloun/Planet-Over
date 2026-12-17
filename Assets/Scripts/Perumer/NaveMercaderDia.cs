using UnityEngine;


public class NaveMercaderDia : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject naveMercader;   

    [Header("Cuando viene")]
    [SerializeField] 
    private int primerDia = 2;         
    [SerializeField] 
    private int cadaCuantosDias = 2;   

    void Start()
    {
       
        if (GameManager.Instance == null || naveMercader == null) return;
      
        int dia = GameManager.Instance.CurrentDay;
        bool viene = dia >= primerDia && (dia - primerDia) % cadaCuantosDias == 0;

        naveMercader.SetActive(viene);
    }
}