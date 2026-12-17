using System.Collections;
using UnityEngine;
using DG.Tweening;

public class ResourceDrop : MonoBehaviour
{
    [Header("Recurso")]
    [SerializeField] private TipoRecurso resourceType;
    [SerializeField] private int quanty = 1;
    [SerializeField] private float pickupDelay = 0.5f;

    [Header("Lanzamiento")]
    [SerializeField] private float launchTime = 0.45f;
    [SerializeField] private float launchHeight = 0.5f;

    [Header("Recogida")]
    [SerializeField] private float collectTime = 0.3f;


    private LevelManager levelManager;
    private bool collected;
    private bool canPickup;
    private bool launching;

    public TipoRecurso ResourceType => resourceType;

    // Asigna el recurso desde el enemigo / mineral
    public void SetResourceType(TipoRecurso type)
    {
        resourceType = type;
    }

    private void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();

        // Si nadie lo ha lanzado (enemigos, escena...) se puede recoger tras el delay
        if (launching == false)
        {
            Invoke("EnablePickup", pickupDelay);
        }
    }

    // LANZAMIENTO //

    // Lo manda en arco desde donde está hasta _destino. No se recoge hasta aterrizar
    public void Launch(Vector2 _destino)
    {
        launching = true;
        canPickup = false;
        StartCoroutine(LaunchRoutine(_destino));
    }

    private IEnumerator LaunchRoutine(Vector2 _destino)
    {
        Vector3 start = transform.position;
        Vector3 end = new Vector3(_destino.x, _destino.y, start.z);
        Vector3 baseScale = transform.localScale;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / launchTime;
            float k = Mathf.Clamp01(t);

            // Sale rápido y frena al caer
            float ease = 1f - (1f - k) * (1f - k);

            Vector3 pos = Vector3.Lerp(start, end, ease);
            pos.y += Mathf.Sin(k * Mathf.PI) * launchHeight;

            transform.position = pos;
            transform.localScale = baseScale * Mathf.Lerp(0.3f, 1f, ease);

            yield return null;
        }

        transform.position = end;
        transform.localScale = baseScale;
        launching = false;
        EnablePickup();
    }

    private void EnablePickup()
    {
        canPickup = true;
    }

    // RECOGIDA //

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    // Stay: si el drop aterriza encima del jugador también se recoge al acabar el delay
    private void OnTriggerStay2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void TryCollect(Collider2D other)
    {
        if (canPickup == false || collected == true)
        {
            return;
        }

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null)
        {
            return;
        }

        if (levelManager == null)
        {
            levelManager = FindObjectOfType<LevelManager>();
        }

        if (levelManager == null)
        {
            Debug.LogError("No s'ha trobat el LevelManager!");
            return;
        }

                collected = true;
        Collect(player.transform);
    }

    // RECOGIDA ANIMADA //

    // Vuela hacia el jugador y se hace pequeño. El item se suma al llegar
    private void Collect(Transform _target)
    {
        // Ya no puede volver a activar el trigger
        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
        {
            col.enabled = false;
        }

        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;

        // Se sigue al jugador cada frame por si se mueve durante la animación
        DOVirtual.Float(0f, 1f, collectTime, (float _t) =>
        {
            if (_target == null)
            {
                return;
            }

            transform.position = Vector3.Lerp(startPos, _target.position, _t);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, _t);
        })
        .SetEase(Ease.InQuad)
        .SetLink(gameObject)
        .OnComplete(() =>
        {
            levelManager.AddItem(resourceType, quanty);
            Debug.Log("RECURS RECOLLIT: " + resourceType + " x" + quanty);
            Destroy(gameObject);
        });
    }
}
