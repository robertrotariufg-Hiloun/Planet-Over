
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class PickupNotificationItem : MonoBehaviour
{
    [Header("Referències")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemText;

    [Header("Temps")]
    [SerializeField] private float duration = 3f;
    [SerializeField] private float fadeDuration = 0.25f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Setup(Sprite icon, string text)
    {
        Debug.Log("SETUP NOTIFICACIÓ: " + text);

        if (itemIcon != null)
            itemIcon.sprite = icon;
        else
            Debug.LogError("ItemIcon no està assignat!");

        if (itemText != null)
            itemText.text = text;
        else
            Debug.LogError("ItemText no està assignat!");

        canvasGroup.alpha = 1f;

        StopAllCoroutines();
        StartCoroutine(Disappear());
    }

    private IEnumerator Disappear()
    {
        Debug.Log("NOTIFICACIÓ: Comença el temporitzador");

        yield return new WaitForSeconds(duration);

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                1f,
                0f,
                timer / fadeDuration
            );

            yield return null;
        }

        Destroy(gameObject);
    }
}
