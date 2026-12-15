using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HungerBar : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Image fill;
    [SerializeField] RectTransform bar;
    [SerializeField] Text hungerText;

    [Header("Colores")]
    [SerializeField] Color normal = new Color(0.95f, 0.62f, 0.25f);
    [SerializeField] Color low = new Color(0.88f, 0.30f, 0.30f);
    [SerializeField] float lowThreshold = 0.25f;

    Tween fillTween, punchTween;

    public void UpdateBar(float current, float max)
    {
        float p = Mathf.Clamp01(current / max);
        hungerText.text = $"{Mathf.CeilToInt(current)}/{Mathf.RoundToInt(max)}";
        fill.color = p <= lowThreshold ? low : normal;

        if (fillTween.IsActive())
            return;

        fill.fillAmount = p;
    }

    public void Eat(float current, float max)
    {
        float p = Mathf.Clamp01(current / max);

        fillTween?.Kill();
        fillTween = fill.DOFillAmount(p, 0.4f).SetEase(Ease.OutBack);

        punchTween?.Kill(true);
        bar.localScale = Vector3.one;
        punchTween = bar.DOPunchScale(Vector3.one * 0.12f, 0.3f, 6, 0.5f);

        UpdateBar(current, max);
    }
}