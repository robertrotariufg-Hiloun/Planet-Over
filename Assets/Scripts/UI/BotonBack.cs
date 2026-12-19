using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class BotonBack : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float escalaHover = 1.08f;
    [SerializeField] private float escalaPulsado = 0.9f;
    [SerializeField] private float duracion = 0.12f;

    private RectTransform rect;
    private Vector3 escalaBase;
    private bool encima;

    private void Awake()
    {
        rect = (RectTransform)transform;
        escalaBase = rect.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        encima = true;
        Escalar(escalaHover, Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        encima = false;
        Escalar(1f, Ease.OutQuad);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Escalar(escalaPulsado, Ease.OutQuad);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        rect.DOKill();
        rect.DOScale(escalaBase * (encima ? escalaHover : 1f), duracion * 3f).SetEase(Ease.OutElastic).SetUpdate(true);
        rect.DOPunchRotation(new Vector3(0f, 0f, 6f), duracion * 3f, 10, 1f).SetUpdate(true);
    }

    private void Escalar(float factor, Ease ease)
    {
        rect.DOKill();
        rect.DOScale(escalaBase * factor, duracion).SetEase(ease).SetUpdate(true);
    }

    private void OnDisable()
    {
        rect.DOKill();
        rect.localScale = escalaBase;
        rect.localRotation = Quaternion.identity;
    }
}