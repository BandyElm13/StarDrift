using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFade : MonoBehaviour
{
    static SceneFade instance;
    CanvasGroup group;
    bool busy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        Ensure();
        SceneManager.sceneLoaded += (_, __) =>
        {
            if (instance != null)
                instance.StartCoroutine(instance.Fade(1f, 0f, 0.35f));
        };
    }

    public static void Ensure()
    {
        if (instance != null)
            return;
        var go = new GameObject("StarDrift Fade");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SceneFade>();
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;
        go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        var image = new GameObject("Fade").AddComponent<Image>();
        image.transform.SetParent(go.transform, false);
        image.color = Color.black;
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = Vector2.zero;
        image.rectTransform.offsetMax = Vector2.zero;
        image.raycastTarget = false;
        instance.group = go.AddComponent<CanvasGroup>();
        instance.group.alpha = 0f;
        instance.group.blocksRaycasts = false;
    }

    public static void Load(string scene)
    {
        if (string.IsNullOrEmpty(scene))
            return;
        Ensure();
        if (!instance.busy)
            instance.StartCoroutine(instance.LoadRoutine(scene));
    }

    IEnumerator LoadRoutine(string scene)
    {
        busy = true;
        Time.timeScale = 1f;
        PauseMenu.ForceClose();
        yield return Fade(0f, 1f, 0.28f);
        SceneManager.LoadScene(scene);
        busy = false;
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        group.alpha = from;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
            yield return null;
        }
        group.alpha = to;
    }
}
