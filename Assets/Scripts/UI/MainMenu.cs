using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] string playGame;
    [SerializeField] Camera cam;
    [SerializeField] Slider slider;

    GameObject settingsRoot;
    Quaternion menuRotation;
    bool settingsOpen;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (cam != null)
            menuRotation = cam.transform.rotation;

        float saved = SaveGame.Data.master;
        AudioListener.volume = saved;
        if (slider != null)
        {
            slider.value = saved;
            slider.onValueChanged.AddListener(Volume);
        }
        StyleExisting();
    }

    void StyleExisting()
    {
        var buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);
        for (int i = 0; i < buttons.Length; i++)
        {
            var colors = buttons[i].colors;
            colors.highlightedColor = StarDriftWidgets.Violet;
            colors.pressedColor = new Color(0.35f, 0.18f, 0.55f);
            buttons[i].colors = colors;
        }
        var title = GameObject.Find("Star Drift");
        if (title != null)
        {
            var text = title.GetComponent<TMPro.TMP_Text>();
            if (text != null)
                text.color = StarDriftWidgets.Gold;
        }
    }

    public void Play()
    {
        AudioBus.Play2D("ui", 0.5f);
        SceneFade.Load(playGame);
    }

    public void Settings()
    {
        if (cam != null)
            cam.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
        if (settingsRoot == null)
        {
            var canvas = StarDriftWidgets.ScreenCanvas("Menu Settings", 40);
            settingsRoot = canvas.gameObject;
            var panel = StarDriftWidgets.Panel(canvas.transform, new Vector2(0.2f, 0.06f), new Vector2(0.8f, 0.94f), StarDriftWidgets.Ink);
            var scroll = panel.gameObject.AddComponent<ScrollRect>();
            var content = new GameObject("Content");
            content.transform.SetParent(panel, false);
            var rt = content.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, 1200f);
            scroll.content = rt;
            scroll.viewport = panel;
            scroll.horizontal = false;
            StarDriftWidgets.BuildSettings(content.transform);
            StarDriftWidgets.Button(content.transform, "Back", Back, 640f, 56f);
        }
        settingsRoot.SetActive(true);
        settingsOpen = true;
    }

    public void Back()
    {
        if (cam != null)
            cam.transform.rotation = menuRotation == Quaternion.identity ? Quaternion.Euler(0f, 0f, 0f) : menuRotation;
        if (settingsRoot != null)
            settingsRoot.SetActive(false);
        settingsOpen = false;
    }

    public void Volume(float value)
    {
        SaveGame.Data.master = value;
        SaveGame.ApplySettings();
        SaveGame.Write();
    }

    public void Exit()
    {
        Application.Quit();
    }

    void Update()
    {
        if (!settingsOpen)
            return;
        var title = GameObject.Find("Star Drift");
        if (title == null)
            return;
        var text = title.GetComponent<TMPro.TMP_Text>();
        if (text != null)
            text.color = Color.Lerp(StarDriftWidgets.Gold, StarDriftWidgets.Violet, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 1.5f));
    }
}
