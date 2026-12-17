using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Visor grande de un objeto (grabadora, colgante, insignia...)
// Va en la Imagen que se ve en pantalla (hija del panel)
// Flujo: E abre -> raton encima = resaltado -> click = animacion -> E cierra
public class VisorObjeto : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Referencias")]
    public GameObject panel;          // el panel entero (fondo oscuro + imagen)
    public Image imagen;              // la Imagen donde se ve el objeto

    [Header("Sprites")]
    public Sprite spriteNormal;       // el objeto grande normal
    public Sprite spriteResaltado;    // el objeto con el brillo (raton encima)
    public Sprite[] frames;           // los fotogramas de la animacion

    [Header("Animacion")]
    public float fps = 10f;           // fotogramas por segundo
    public bool enBucle = false;      // true = gira sin parar (grabadora), click otra vez para parar
    public AudioClip sonido;          // sonido al hacer click (opcional)
    public bool reiniciarAlCerrar = true;   // true = al cerrar con E vuelve al principio y se puede repetir

    [Header("Tamano")]
    public int escala = 8;            // cuantas veces se agranda el pixel art (siempre entero)

    [HideInInspector] public bool estaAbierto;
    [HideInInspector] public int frameCierre = -1;   // frame en que se cerro (para no reabrir con la misma E)

    AudioSource fuente;
    bool animando;
    bool yaHecho;                     // la animacion ya se hizo (colgante abierto, insignia girada)
    int frameApertura;
    float escalaTiempoAntes;
    bool cursorVisibleAntes;
    CursorLockMode cursorLockAntes;

    void Awake()
    {
        // Preparamos el AudioSource para el sonido
        fuente = GetComponent<AudioSource>();
        if (fuente == null) fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
    }

    // ---------- Abrir y cerrar ----------

    public void Abrir()
    {
        panel.SetActive(true);
        estaAbierto = true;
        frameApertura = Time.frameCount;

        // Paramos el juego y enseñamos el raton
        escalaTiempoAntes = Time.timeScale;
        Time.timeScale = 0f;
        cursorVisibleAntes = Cursor.visible;
        cursorLockAntes = Cursor.lockState;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // Si la animacion ya se hizo, enseñamos el ultimo fotograma
        if (yaHecho && frames.Length > 0) Poner(frames[frames.Length - 1]);
        else Poner(spriteNormal);
    }

    public void Cerrar()
    {
        // 1. Paramos la animacion y el sonido
        StopAllCoroutines();
        fuente.Stop();

        // 2. Reiniciamos el objeto para poder volver a interactuar (o lo dejamos como estaba)
        if (reiniciarAlCerrar) yaHecho = false;
        else if (animando && !enBucle && frames.Length > 0) yaHecho = true;
        animando = false;

        // 3. Cerramos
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

        // E cierra (no en el mismo frame en que se abrio, si no se cerraria solo)
        if (Input.GetKeyDown(KeyCode.E) && Time.frameCount > frameApertura) Cerrar();
    }

    // ---------- Raton ----------

    public void OnPointerEnter(PointerEventData datos)
    {
        // Resaltado solo si no hay animacion ni esta ya hecha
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
        if (frames.Length == 0) return;    // sin animacion (planta): el click no hace nada

        // Si gira en bucle, otro click lo para
        if (animando && enBucle) { Parar(); return; }

        // Si ya esta animando o ya esta hecho, no hacemos nada
        if (animando || yaHecho) return;

        StartCoroutine(Animar());
    }

    // ---------- Animacion ----------

    IEnumerator Animar()
    {
        animando = true;

        // 1. Sonido
        if (sonido != null)
        {
            fuente.clip = sonido;
            fuente.loop = enBucle;
            fuente.Play();
        }

        // 2. Pasamos los fotogramas (con tiempo real, porque el juego esta parado)
        do
        {
            for (int i = 0; i < frames.Length; i++)
            {
                Poner(frames[i]);
                yield return new WaitForSecondsRealtime(1f / fps);
            }
        } while (enBucle);

        // 3. Terminado (el ultimo fotograma se queda puesto)
        animando = false;
        yaHecho = true;
    }

    void Parar()
    {
        StopAllCoroutines();
        fuente.Stop();
        animando = false;
        Poner(spriteResaltado != null ? spriteResaltado : spriteNormal);   // el raton sigue encima
    }

    // Cambia el sprite y ajusta el tamaño (pixel art con escala entera)
    void Poner(Sprite s)
    {
        if (s == null) return;
        imagen.sprite = s;
        imagen.rectTransform.sizeDelta = s.rect.size * escala;
    }
}