using UnityEngine;

// Ponlo en un objeto vacío de cada escena.
public class MusicaEscena : MonoBehaviour
{
    [SerializeField] 
    private AudioClip musica;
    [SerializeField, Range(0f, 1f)] 
    private float volumen = 1f;
    [SerializeField] 
    private bool pararMusicaSiNoHay = false;

    private void Start()
    {
        if (AudioManager.instance == null)
            return;

        if (musica != null)
            AudioManager.instance.PlayMusic(musica, true, volumen);
        else if (pararMusicaSiNoHay)
            AudioManager.instance.StopMusic();
    }
}