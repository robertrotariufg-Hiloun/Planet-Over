using UnityEngine;

public class AvisoTiempo : MonoBehaviour
{
    [Header("Aviso")]
    [SerializeField] private float segundosAviso = 60f;

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoAviso;

    private bool yaSono;

    private void Start()
    {
        GameManager gm = GameManager.Instance;

        if (gm != null && Restante(gm) <= segundosAviso)
            yaSono = true;
    }

    private void Update()
    {
        if (yaSono)
            return;

        GameManager gm = GameManager.Instance;

        if (gm == null || !gm.ExpeditionActive || gm.ExpeditionDone)
            return;

        if (Restante(gm) <= segundosAviso)
        {
            yaSono = true;
            Sonar(sonidoAviso);
        }
    }

    private float Restante(GameManager gm)
    {
        return gm.DayDuration - gm.ElapsedTime;
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }
}