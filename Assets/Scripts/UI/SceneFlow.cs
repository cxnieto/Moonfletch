using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFlow : MonoBehaviour
{
    private const float FadeOut = 0.35f;
    private const float FadeIn = 0.5f;

    private static SceneFlow instance;
    private CanvasGroup group;
    private bool loading;

    public static void Load(string sceneName)
    {
        Ensure();
        if (instance.loading) return;
        instance.StartCoroutine(instance.Run(sceneName));
    }

    private static void Ensure()
    {
        if (instance != null) return;

        Canvas canvas = UiKit.MakeCanvas("SceneFlow", 1000);
        DontDestroyOnLoad(canvas.gameObject);
        instance = canvas.gameObject.AddComponent<SceneFlow>();

        Image black = UiKit.Fill(canvas.transform, Color.black);
        black.raycastTarget = true;
        instance.group = canvas.gameObject.AddComponent<CanvasGroup>();
        instance.group.alpha = 0f;
        instance.group.blocksRaycasts = false;
    }

    private IEnumerator Run(string sceneName)
    {
        loading = true;
        group.blocksRaycasts = true;
        yield return Fade(0f, 1f, FadeOut);

        Time.timeScale = 1f;
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        while (operation != null && !operation.isDone) yield return null;
        yield return null;

        yield return Fade(1f, 0f, FadeIn);
        group.blocksRaycasts = false;
        loading = false;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        group.alpha = to;
    }
}
