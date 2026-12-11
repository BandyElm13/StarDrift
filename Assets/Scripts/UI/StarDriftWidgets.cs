using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static class StarDriftWidgets
{
    static Sprite white;
    static TMP_FontAsset font;

    public static readonly Color Ink = new Color(0.05f, 0.04f, 0.1f, 0.92f);
    public static readonly Color Violet = new Color(0.62f, 0.38f, 1f, 1f);
    public static readonly Color Gold = new Color(1f, 0.82f, 0.35f, 1f);
    public static readonly Color Aqua = new Color(0.4f, 0.9f, 1f, 1f);
    public static readonly Color Danger = new Color(0.95f, 0.25f, 0.35f, 1f);

    public static Sprite White
    {
        get
        {
            if (white != null)
                return white;
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            white = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            return white;
        }
    }

    public static TMP_FontAsset Font
    {
        get
        {
            if (font != null)
                return font;
            font = TMP_Settings.defaultFontAsset;
            if (font == null)
                font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            return font;
        }
    }

    public static Canvas ScreenCanvas(string name, int sort)
    {
        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sort;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        go.AddComponent<GraphicRaycaster>();
        EnsureEventSystem();
        return canvas;
    }

    public static void EnsureEventSystem()
    {
        if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null)
            return;
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    public static RectTransform Panel(Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        var image = new GameObject("Panel").AddComponent<Image>();
        image.transform.SetParent(parent, false);
        image.sprite = White;
        image.color = color;
        image.rectTransform.anchorMin = anchorMin;
        image.rectTransform.anchorMax = anchorMax;
        image.rectTransform.offsetMin = Vector2.zero;
        image.rectTransform.offsetMax = Vector2.zero;
        return image.rectTransform;
    }

    public static TextMeshProUGUI Label(Transform parent, string text, float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var go = new GameObject("Label");
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.font = Font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        var layout = go.AddComponent<LayoutElement>();
        layout.preferredHeight = size + 18f;
        layout.minHeight = size + 8f;
        var rt = tmp.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(16, 8);
        rt.offsetMax = new Vector2(-16, -8);
        return tmp;
    }

    public static Button Button(Transform parent, string text, Action onClick, float width = 420f, float height = 64f)
    {
        var image = new GameObject(text).AddComponent<Image>();
        image.transform.SetParent(parent, false);
        image.sprite = White;
        image.color = new Color(0.16f, 0.1f, 0.28f, 0.95f);
        var rt = image.rectTransform;
        rt.sizeDelta = new Vector2(width, height);
        var layout = image.gameObject.AddComponent<LayoutElement>();
        layout.preferredHeight = height;
        layout.minHeight = height;
        layout.preferredWidth = width;
        var button = image.gameObject.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = image.color;
        colors.highlightedColor = Violet;
        colors.pressedColor = new Color(0.35f, 0.2f, 0.6f, 1f);
        colors.selectedColor = Violet;
        button.colors = colors;
        button.onClick.AddListener(() =>
        {
            AudioBus.Play2D("ui", 0.45f);
            onClick?.Invoke();
        });
        var label = Label(image.transform, text, 28f, Color.white);
        label.fontStyle = FontStyles.Bold;
        return button;
    }

    public static Slider Slider(Transform parent, float value, float min, float max, Action<float> changed, string caption)
    {
        var row = new GameObject(caption);
        row.transform.SetParent(parent, false);
        var rowRt = row.AddComponent<RectTransform>();
        rowRt.sizeDelta = new Vector2(640f, 48f);
        var rowLayout = row.AddComponent<LayoutElement>();
        rowLayout.preferredHeight = 52f;
        rowLayout.minHeight = 52f;
        Label(row.transform, caption, 22f, Aqua, TextAlignmentOptions.Left).rectTransform.anchorMax = new Vector2(0.42f, 1f);

        var sliderGo = new GameObject("Slider");
        sliderGo.transform.SetParent(row.transform, false);
        var rt = sliderGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.44f, 0.2f);
        rt.anchorMax = new Vector2(0.98f, 0.8f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var slider = sliderGo.AddComponent<Slider>();
        var bg = new GameObject("Background").AddComponent<Image>();
        bg.transform.SetParent(sliderGo.transform, false);
        bg.sprite = White;
        bg.color = new Color(1, 1, 1, 0.15f);
        bg.rectTransform.anchorMin = Vector2.zero;
        bg.rectTransform.anchorMax = Vector2.one;
        bg.rectTransform.offsetMin = Vector2.zero;
        bg.rectTransform.offsetMax = Vector2.zero;
        var fillArea = new GameObject("Fill Area").AddComponent<RectTransform>();
        fillArea.SetParent(sliderGo.transform, false);
        fillArea.anchorMin = Vector2.zero;
        fillArea.anchorMax = Vector2.one;
        fillArea.offsetMin = new Vector2(8, 8);
        fillArea.offsetMax = new Vector2(-8, -8);
        var fill = new GameObject("Fill").AddComponent<Image>();
        fill.transform.SetParent(fillArea, false);
        fill.sprite = White;
        fill.color = Violet;
        fill.rectTransform.anchorMin = Vector2.zero;
        fill.rectTransform.anchorMax = Vector2.one;
        fill.rectTransform.offsetMin = Vector2.zero;
        fill.rectTransform.offsetMax = Vector2.zero;
        slider.fillRect = fill.rectTransform;
        slider.targetGraphic = bg;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = value;
        slider.onValueChanged.AddListener(v => changed?.Invoke(v));
        return slider;
    }

    public static void BuildSettings(Transform parent)
    {
        var layout = parent.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.spacing = 8f;
        layout.padding = new RectOffset(24, 24, 16, 16);
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;
        var fitter = parent.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Label(parent, "Settings", 40f, Gold).rectTransform.sizeDelta = new Vector2(0, 56);

        Slider(parent, SaveGame.Data.master, 0f, 1f, v =>
        {
            SaveGame.Data.master = v;
            SaveGame.ApplySettings();
            SaveGame.Write();
        }, "Master");
        Slider(parent, SaveGame.Data.music, 0f, 1f, v =>
        {
            SaveGame.Data.music = v;
            SaveGame.ApplySettings();
            SaveGame.Write();
        }, "Music");
        Slider(parent, SaveGame.Data.sfx, 0f, 1f, v =>
        {
            SaveGame.Data.sfx = v;
            SaveGame.ApplySettings();
            SaveGame.Write();
        }, "SFX");
        Slider(parent, SaveGame.Data.sensitivity, 0.2f, 3f, v =>
        {
            SaveGame.Data.sensitivity = v;
            SaveGame.Write();
        }, "Mouse Sensitivity");
        Slider(parent, SaveGame.Data.fov, 50f, 100f, v =>
        {
            SaveGame.Data.fov = v;
            SaveGame.Write();
        }, "Field of View");

        Toggle(parent, "Invert Y", SaveGame.Data.invertY, v => { SaveGame.Data.invertY = v; SaveGame.Write(); });
        Toggle(parent, "Screen Shake", SaveGame.Data.screenShake, v => { SaveGame.Data.screenShake = v; SaveGame.Write(); });
        Toggle(parent, "Post Processing", SaveGame.Data.postProcessing, v =>
        {
            SaveGame.Data.postProcessing = v;
            SaveGame.Write();
            var cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            for (int i = 0; i < cams.Length; i++)
            {
                var data = cams[i].GetUniversalAdditionalCameraData();
                if (data != null)
                    data.renderPostProcessing = v;
            }
        });
        Toggle(parent, "Damage Numbers", SaveGame.Data.damageNumbers, v => { SaveGame.Data.damageNumbers = v; SaveGame.Write(); });
        Toggle(parent, "Hold To Fire", SaveGame.Data.holdToFire, v => { SaveGame.Data.holdToFire = v; SaveGame.Write(); });
        Toggle(parent, "Fullscreen", SaveGame.Data.fullscreen, v =>
        {
            SaveGame.Data.fullscreen = v;
            Screen.fullScreen = v;
            SaveGame.Write();
        });

        if (QualitySettings.names != null && QualitySettings.names.Length > 0)
        {
            Button(parent, "Quality: " + QualitySettings.names[QualitySettings.GetQualityLevel()], null, 640f, 52f);
            var qualityButton = parent.GetChild(parent.childCount - 1).GetComponent<Button>();
            qualityButton.onClick.AddListener(() =>
            {
                int next = (QualitySettings.GetQualityLevel() + 1) % QualitySettings.names.Length;
                SaveGame.Data.quality = next;
                QualitySettings.SetQualityLevel(next, true);
                SaveGame.Write();
                qualityButton.GetComponentInChildren<TextMeshProUGUI>().text = "Quality: " + QualitySettings.names[next];
            });
        }

        RebindRow(parent, "Jump", StarDriftInput.JumpAction);
        RebindRow(parent, "Sprint", StarDriftInput.SprintAction);
        RebindRow(parent, "Reload", StarDriftInput.ReloadAction);
        RebindRow(parent, "Gravity Shift", StarDriftInput.GravityAction);
        RebindRow(parent, "Pause", StarDriftInput.PauseAction);

        Button(parent, "Reset Progress", () =>
        {
            SaveGame.ResetProgress();
            SceneFade.Load("StarDrift Menu");
        }, 640f, 52f);
    }

    public static void Toggle(Transform parent, string caption, bool value, Action<bool> changed)
    {
        var button = Button(parent, caption + ": " + (value ? "On" : "Off"), null, 640f, 48f);
        bool state = value;
        button.onClick.AddListener(() =>
        {
            state = !state;
            changed?.Invoke(state);
            button.GetComponentInChildren<TextMeshProUGUI>().text = caption + ": " + (state ? "On" : "Off");
        });
    }

    static void RebindRow(Transform parent, string caption, InputAction action)
    {
        if (action == null)
            return;
        var button = Button(parent, caption + "  [" + action.GetBindingDisplayString() + "]", null, 640f, 48f);
        button.onClick.AddListener(() =>
        {
            var label = button.GetComponentInChildren<TextMeshProUGUI>();
            label.text = caption + "  [press a key]";
            action.PerformInteractiveRebinding()
                .WithControlsExcluding("<Mouse>/position")
                .WithControlsExcluding("<Mouse>/delta")
                .OnComplete(op =>
                {
                    label.text = caption + "  [" + action.GetBindingDisplayString() + "]";
                    op.Dispose();
                    StarDriftInput.SaveBindings();
                })
                .Start();
        });
    }
}
