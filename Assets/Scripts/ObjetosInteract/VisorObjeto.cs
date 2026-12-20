using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VisorObjeto : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Referencias")]
    public GameObject panel;
    public Image imagen;

    [Header("Sprites")]
    public Sprite spriteNormal;
    public Sprite spriteResaltado;
    public Sprite[] frames;

    [Header("Animacion")]
    public float fps = 10f;
    public bool enBucle = false;
    public AudioClip sonido;
    public AudioClip sonidoParar;
    public bool reiniciarAlCerrar = true;

    [Header("Tamano")]
    public int escala = 8;

    [HideInInspector] public bool estaAbierto;
    [HideInInspector] public int frameCierre = -1;

    AudioSource fuente;
    bool animando;
    bool yaHecho;
    int frameApertura;
    float escalaTiempoAntes;
    bool cursorVisibleAntes;
    CursorLockMode cursorLockAntes;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();
        if (fuente == null) fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
    }

    public void Abrir()
    {
        panel.SetActive(true);
        estaAbierto = true;
        frameApertura = Time.frameCount;

        escalaTiempoAntes = Time.timeScale;
        Time.timeScale = 0f;
        cursorVisibleAntes = Cursor.visible;
        cursorLockAntes = Cursor.lockState;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (yaHecho && frames.Length > 0) Poner(frames[frames.Length - 1]);
        else Poner(spriteNormal);
    }

    public void Cerrar()
    {
        if (animando && enBucle) Sonar(sonidoParar);
        StopAllCoroutines();
        fuente.Stop();

        if (reiniciarAlCerrar) yaHecho = false;
        else if (animando && !enBucle && frames.Length > 0) yaHecho = true;
        animando = false;

        estaAbierto = false;
        frameCierre = Time.frameCount;
        panel.SetActive(false);

        Time.timeScale = escalaTiempoAntes;
        Cursor.visible = cursorVisibleAntes;
        Cursor.lockState = cursorLockAntes;
    }

    void Update()
    {
        if (!estaAbierto) return;

        if (Input.GetKeyDown(KeyCode.E) && Time.frameCount > frameApertura) Cerrar();
    }

    public void OnPointerEnter(PointerEventData datos)
    {
        if (animando || yaHecho) return;
        if (spriteResaltado != null) Poner(spriteResaltado);
    }

    public void OnPointerExit(PointerEventData datos)
    {
        if (animando || yaHecho) return;
        Poner(spriteNormal);
    }

    public void OnPointerClick(PointerEventData datos)
    {
        if (!estaAbierto) return;
        if (frames.Length == 0) return;

        if (animando && enBucle) { Parar(); return; }

        if (animando || yaHecho) return;

        StartCoroutine(Animar());
    }

    IEnumerator Animar()
    {
        animando = true;

        if (sonido != null)
        {
            fuente.clip = sonido;
            fuente.loop = enBucle;
            fuente.Play();
        }

        do
        {
            for (int i = 0; i < frames.Length; i++)
            {
                Poner(frames[i]);
                yield return new WaitForSecondsRealtime(1f / fps);
            }
        } while (enBucle);

        animando = false;
        yaHecho = true;
    }

    void Parar()
    {
        StopAllCoroutines();
        fuente.Stop();
        Sonar(sonidoParar);
        animando = false;
        Poner(spriteResaltado != null ? spriteResaltado : spriteNormal);
    }

    void Poner(Sprite s)
    {
        if (s == null) return;
        imagen.sprite = s;
        imagen.rectTransform.sizeDelta = s.rect.size * escala;
    }

    void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }
}