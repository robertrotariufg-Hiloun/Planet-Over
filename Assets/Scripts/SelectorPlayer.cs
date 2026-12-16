using UnityEngine;

public class SelectorPlayer : MonoBehaviour
{
    [Header("Personajes")]
    [SerializeField] 
    private GameObject player1;
    [SerializeField] 
    private GameObject player2;

    [Header("Iconos UI")]
    [SerializeField] 
    private GameObject iconoPlayer1;
    [SerializeField] 
    private GameObject iconoPlayer2;

    private void Awake()
    {
        bool esPlayer2 = GameManager.Instance != null && GameManager.Instance.IsPlayer2;

        player1.SetActive(!esPlayer2);
        player2.SetActive(esPlayer2);

        iconoPlayer1.SetActive(!esPlayer2);
        iconoPlayer2.SetActive(esPlayer2);

        CamController cam = FindObjectOfType<CamController>();
        if (cam != null)
        {
            if (esPlayer2 == true)
            {
                cam.SetTarget(player2.transform);
            }
            else
            {
                cam.SetTarget(player1.transform);
            }
        }
    }
}
