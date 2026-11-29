using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    private static SceneFader instance;

    public static float fadeDuration = 0.5f; // segundos de cada fundido

    private CanvasGroup group;
    private bool isLoading;

    // Se crea autom�ticamente al iniciar el juego, en cualquier escena
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        if (instance != null) return;
        var go = new GameObject("SceneFader");
        instance = go.AddComponent<SceneFader>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        BuildCanvas();
    }

    private void BuildCanvas()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // por encima de todo

        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;

        var imgGO = new GameObject("Black");
        imgGO.transform.SetParent(transform, false);
        var img = imgGO.AddComponent<Image>();
        img.color = Color.black;

        var rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // �salo en lugar de SceneManager.LoadScene
    public static void LoadScene(string sceneName)
    {
        if (instance == null) Init();
        if (instance.isLoading) return; // evita llamadas dobles
        instance.StartCoroutine(instance.Transition(sceneName));
    }

    private IEnumerator Transition(string sceneName)
    {
        isLoading = true;
        group.blocksRaycasts = true; // bloquea clics durante el fundido

        yield return Fade(1f); // a negro

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;

        yield return null; // un frame para que la escena nueva arranque
        yield return Fade(0f); // de negro a la escena

        group.blocksRaycasts = false;
        isLoading = false;
    }

    private IEnumerator Fade(float target)
    {
        float start = group.alpha;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            group.alpha = Mathf.Lerp(start, target, t / fadeDuration);
            yield return null;
        }
        group.alpha = target;
    }
}