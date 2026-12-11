using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndCredits : MonoBehaviour
{
    [SerializeField] Image Scene1;
    [SerializeField] Image Scene2;
    [SerializeField] Image Scene3;
    [SerializeField] Image Scene4;
    [SerializeField] Image Scene5;
    [SerializeField] Image Scene6;
    [SerializeField] Image Scene7;
    [SerializeField] float displayDuration = 34f;
    [SerializeField] float fadeDuration = 2f;
    [SerializeField] AudioSource creditsMusic;

    Image[] scenes;
    bool skipAll;
    TMPro.TextMeshProUGUI hint;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        scenes = new[] { Scene1, Scene2, Scene3, Scene4, Scene5, Scene6, Scene7 };
        for (int i = 0; i < scenes.Length; i++)
        {
            if (scenes[i] == null)
                continue;
            Color c = scenes[i].color;
            c.a = 0f;
            scenes[i].color = c;
        }
        var canvas = StarDriftWidgets.ScreenCanvas("Skip Hint", 30);
        hint = StarDriftWidgets.Label(canvas.transform, "Press any key to skip a card    ·    Escape returns to the menu", 22f, StarDriftWidgets.Aqua);
        hint.rectTransform.anchorMin = new Vector2(0.15f, 0.02f);
        hint.rectTransform.anchorMax = new Vector2(0.85f, 0.1f);
        StartCoroutine(PlayCredits());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || StarDriftInput.PausePressed)
        {
            skipAll = true;
            returnToHub();
        }
    }

    IEnumerator PlayCredits()
    {
        for (int i = 0; i < scenes.Length; i++)
        {
            if (skipAll || scenes[i] == null)
                yield break;
            yield return FadeImage(scenes[i], 0f, 1f);
            float hold = Mathf.Max(0.2f, displayDuration - fadeDuration * 2f);
            float t = 0f;
            while (t < hold && !skipAll)
            {
                if (Input.anyKeyDown && !Input.GetKeyDown(KeyCode.Escape))
                    break;
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            yield return FadeImage(scenes[i], 1f, 0f);
        }
        if (!skipAll)
            returnToHub();
    }

    IEnumerator FadeImage(Image image, float from, float to)
    {
        float elapsed = 0f;
        Color c = image.color;
        while (elapsed < fadeDuration)
        {
            if (skipAll)
                yield break;
            elapsed += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(from, to, elapsed / fadeDuration);
            image.color = c;
            yield return null;
        }
        c.a = to;
        image.color = c;
    }

    public void returnToHub()
    {
        SceneFade.Load("StarDrift Menu");
    }
}
