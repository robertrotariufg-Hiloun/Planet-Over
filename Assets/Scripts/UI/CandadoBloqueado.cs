using DG.Tweening;
using UnityEngine;

public class CandadoBloqueado : MonoBehaviour
{
    [SerializeField] private float duracion = 0.4f;
    [SerializeField] private float angulo = 18f;
    [SerializeField] private float salto = 6f;
    [SerializeField] private float rotacionZ = 203.5f;

    private RectTransform rect;
    private Vector2 posicionBase;

    private void Awake()
    {
        rect = (RectTransform)transform;
        posicionBase = rect.anchoredPosition;
        rect.localRotation = Quaternion.Euler(0f, 0f, rotacionZ);
    }

    public void Agitar()
    {
        rect.DOKill(true);
        rect.anchoredPosition = posicionBase;
        rect.localRotation = Quaternion.Euler(0f, 0f, rotacionZ);

        rect.DOPunchRotation(new Vector3(0f, 0f, angulo), duracion, 12, 0.6f).SetUpdate(true);
        rect.DOPunchAnchorPos(new Vector2(0f, salto), duracion * 0.6f, 6, 0.5f).SetUpdate(true);
        rect.DOPunchScale(Vector3.one * 0.12f, duracion * 0.6f, 6, 0.5f).SetUpdate(true);
    }
}