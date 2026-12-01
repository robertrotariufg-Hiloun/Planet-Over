using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Image fill;
    [SerializeField] Image ghost;
    [SerializeField] RectTransform bar;
    [SerializeField] TMP_Text hpText;

    [Header("Colores")]
    [SerializeField] Color green = new Color(0.43f, 0.80f, 0.47f);
    [SerializeField] Color amber = new Color(1f, 0.78f, 0.25f);
    [SerializeField] Color red = new Color(0.88f, 0.30f, 0.30f);
    [SerializeField] Color flash = Color.white;

    float baseX;
    float lastHp;
    bool initialized;
    Tween fillTween, ghostTween, colorTween, shakeTween;

    void Awake()
    {
        baseX = bar.anchoredPosition.x;
    }

    // Lo llama el PlayerController con SUS variables de vida
    public void UpdateBar(float currentHp, float maxHp)
    {
        float p = Mathf.Clamp01(currentHp / maxHp);
        hpText.text = $"{Mathf.RoundToInt(currentHp)}/{Mathf.RoundToInt(maxHp)}";

        // Primera llamada: colocar la barra sin animar
        if (!initialized)
        {
            initialized = true;
            lastHp = currentHp;
            fill.fillAmount = ghost.fillAmount = p;
            fill.color = HpColor(p);
            return;
        }

        bool tookDamage = currentHp < lastHp;
        lastHp = currentHp;

        // El fill baja con calma
        fillTween?.Kill();
        fillTween = fill.DOFillAmount(p, 0.75f).SetEase(Ease.OutQuint);

        if (tookDamage)
        {
            // Ghost bar: espera 0.4s y alcanza al fill
            ghostTween?.Kill();
            ghostTween = ghost.DOFillAmount(p, 1.0f)
                              .SetEase(Ease.OutQuint)
                              .SetDelay(0.4f);

            // Flash + shake
            colorTween?.Kill();
            colorTween = DOTween.Sequence()
                .Append(fill.DOColor(flash, 0.03f))
                .Append(fill.DOColor(HpColor(p), 0.14f));

            shakeTween?.Kill();
            bar.anchoredPosition = new Vector2(baseX, bar.anchoredPosition.y);
            shakeTween = bar.DOAnchorPosX(baseX - 9f, 0.05f)
                            .SetLoops(2, LoopType.Yoyo);
        }
        else
        {
            // Curación: el ghost sube con el fill
            ghostTween?.Kill();
            ghost.fillAmount = Mathf.Max(ghost.fillAmount, p);
            ghostTween = ghost.DOFillAmount(p, 0.75f).SetEase(Ease.OutQuint);

            colorTween?.Kill();
            colorTween = fill.DOColor(HpColor(p), 0.2f);
        }
    }

    Color HpColor(float p)
    {
        if (p <= 0.25f) return red;
        if (p <= 0.5f) return amber;
        return green;
    }
}