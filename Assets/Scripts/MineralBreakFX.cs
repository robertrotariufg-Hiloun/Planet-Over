using System.Collections;
using UnityEngine;

// Va en el prefab del efecto de rotura. Anima el parámetro _Progress del Shader Graph y se destruye solo
public class MineralBreakFX : MonoBehaviour
{
    [Header("Destellos")]
    [SerializeField] private SpriteRenderer sparkleRenderer;
    [SerializeField] private float duration = 0.8f;

    private MaterialPropertyBlock block;
    private int progressId;

    private void Awake()
    {
        if (sparkleRenderer == null)
        {
            sparkleRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        block = new MaterialPropertyBlock();
        progressId = Shader.PropertyToID("_Progress");
    }

    private void Start()
    {
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            SetProgress(Mathf.Clamp01(t));
            yield return null;
        }

        Destroy(gameObject);
    }

    private void SetProgress(float _value)
    {
        if (sparkleRenderer == null)
        {
            return;
        }

        sparkleRenderer.GetPropertyBlock(block);
        block.SetFloat(progressId, _value);
        sparkleRenderer.SetPropertyBlock(block);
    }
}
