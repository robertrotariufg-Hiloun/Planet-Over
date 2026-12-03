using UnityEngine;
using UnityEngine.InputSystem;

public class VentanalController : MonoBehaviour
{
    [SerializeField] private GameObject promptCanvas;   
    [SerializeField] private string sceneToLoad;        
    [SerializeField] private KeyCode interactKey = KeyCode.E;


    private bool playerInside;

    private void Start()
    {
            promptCanvas.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactKey) && playerInside == true)
        {
            SceneFader.LoadScene(sceneToLoad);
            playerInside = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.tag == "Player")
        {
            playerInside = true;
            promptCanvas.SetActive(true);
        }


    }


    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {

            playerInside = false;
            promptCanvas.SetActive(false);
        }

    }
}