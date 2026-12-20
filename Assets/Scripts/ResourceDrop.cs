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

    [Header("Sonidos")]
    [SerializeField] private AudioClip[] sonidosRecoger;

    private LevelManager levelManager;
    private bool collected;
    private bool canPickup;
    private bool launching;

    public TipoRecurso ResourceType => resourceType;

    public void SetResourceType(TipoRecurso type)
    {
        resourceType = type;
    }

    private void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();

        if (resourceType == TipoRecurso.PlantaRoja || resourceType == TipoRecurso.PlantaAzul)
        {
            quanty = TablaProbabilidades.Cantidad(resourceType);
        }

        if (!launching)
        {
            Invoke("EnablePickup", pickupDelay);
        }
    }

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

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void TryCollect(Collider2D other)
    {
        if (!canPickup || collected)
        {
            return;
        }

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null)
        {
            return;
        }

        collected = true;
        SonidoMundo.SonarAleatorio(sonidosRecoger, transform.position);
        Collect(player.transform);
    }

    private void Collect(Transform _target)
    {
        GetComponent<Collider2D>().enabled = false;

        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;

        DOVirtual.Float(0f, 1f, collectTime, (float _t) =>
        {
            transform.position = Vector3.Lerp(startPos, _target.position, _t);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, _t);
        })
        .SetEase(Ease.InQuad)
        .SetLink(gameObject)
        .OnComplete(() =>
        {
            levelManager.AddItem(resourceType, quanty);
            Destroy(gameObject);
        });
    }
}