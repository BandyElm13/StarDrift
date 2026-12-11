using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    static PauseMenu instance;
    GameObject root;
    GameObject mainPage;
    GameObject settingsPage;

    public static void Toggle()
    {
        if (instance == null)
            Create();
        if (IsOpen)
            instance.Close();
        else
            instance.Open();
    }

    public static void ForceClose()
    {
        if (instance != null && IsOpen)
            instance.Close();
    }

    static void Create()
    {
        var canvas = StarDriftWidgets.ScreenCanvas("Pause Menu", 300);
        instance = canvas.gameObject.AddComponent<PauseMenu>();
        instance.Build(canvas.transform);
        instance.root.SetActive(false);
    }

    void Build(Transform parent)
    {
        root = StarDriftWidgets.Panel(parent, Vector2.zero, Vector2.one, new Color(0.02f, 0.01f, 0.05f, 0.72f)).gameObject;

        mainPage = new GameObject("Main");
        mainPage.transform.SetParent(root.transform, false);
        var mainRt = mainPage.AddComponent<RectTransform>();
        mainRt.anchorMin = new Vector2(0.3f, 0.12f);
        mainRt.anchorMax = new Vector2(0.7f, 0.88f);
        mainRt.offsetMin = Vector2.zero;
        mainRt.offsetMax = Vector2.zero;
        var layout = mainPage.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 12f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        StarDriftWidgets.Label(mainPage.transform, "Paused", 54f, StarDriftWidgets.Gold);
        StarDriftWidgets.Button(mainPage.transform, "Resume", Close);
        StarDriftWidgets.Button(mainPage.transform, "Settings", ShowSettings);
        StarDriftWidgets.Button(mainPage.transform, "Restart Level", () =>
        {
            string scene = GameSession.LastGameplayScene;
            if (string.IsNullOrEmpty(scene))
                scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            SceneFade.Load(scene);
        });
        StarDriftWidgets.Button(mainPage.transform, "Hub", () => SceneFade.Load("StarDriftHub"));
        StarDriftWidgets.Button(mainPage.transform, "Main Menu", () => SceneFade.Load("StarDrift Menu"));

        settingsPage = new GameObject("Settings");
        settingsPage.transform.SetParent(root.transform, false);
        var setRt = settingsPage.AddComponent<RectTransform>();
        setRt.anchorMin = new Vector2(0.18f, 0.06f);
        setRt.anchorMax = new Vector2(0.82f, 0.94f);
        setRt.offsetMin = Vector2.zero;
        setRt.offsetMax = Vector2.zero;
        var scroll = settingsPage.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        var content = new GameObject("Content");
        content.transform.SetParent(settingsPage.transform, false);
        var contentRt = content.AddComponent<RectTransform>();
        contentRt.anchorMin = new Vector2(0f, 1f);
        contentRt.anchorMax = new Vector2(1f, 1f);
        contentRt.pivot = new Vector2(0.5f, 1f);
        contentRt.anchoredPosition = Vector2.zero;
        contentRt.sizeDelta = new Vector2(0, 800);
        scroll.content = contentRt;
        scroll.viewport = setRt;
        StarDriftWidgets.BuildSettings(content.transform);
        StarDriftWidgets.Button(content.transform, "Back", ShowMain, 640f, 56f);
        settingsPage.SetActive(false);
    }

    void Open()
    {
        IsOpen = true;
        root.SetActive(true);
        ShowMain();
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Close()
    {
        IsOpen = false;
        if (root != null)
            root.SetActive(false);
        Time.timeScale = 1f;
        if (GameSession.IsLevel(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void ShowSettings()
    {
        mainPage.SetActive(false);
        settingsPage.SetActive(true);
    }

    void ShowMain()
    {
        mainPage.SetActive(true);
        settingsPage.SetActive(false);
    }
}
