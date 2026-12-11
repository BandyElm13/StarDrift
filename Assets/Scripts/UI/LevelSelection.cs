using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelection : MonoBehaviour
{
    [SerializeField] string levelA;
    [SerializeField] string levelB;
    [SerializeField] string levelC;

    string hubWorld = "StarDriftHub";

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        var canvas = StarDriftWidgets.ScreenCanvas("Variant Info", 12);
        var panel = StarDriftWidgets.Panel(canvas.transform, new Vector2(0.62f, 0.18f), new Vector2(0.97f, 0.82f), StarDriftWidgets.Ink);
        string text = "Choose a path\n\n"
            + Line("Standard", levelA, "The level as it was built.")
            + "\n" + Line("Timed", levelB, "A countdown. Under 10 seconds the clock panics.")
            + "\n" + Line("Dare Devil", levelC, "You have 1 HP. The grade shifts red.");
        var label = StarDriftWidgets.Label(panel, text, 22f, Color.white, TMPro.TextAlignmentOptions.TopLeft);
        label.fontSize = 22f;
    }

    string Line(string title, string scene, string blurb)
    {
        if (string.IsNullOrEmpty(scene))
            return title + "\n" + blurb + "\n";
        bool done = SaveGame.IsComplete(scene);
        float best = SaveGame.GetBest(scene);
        string mark = done ? "Complete" : "Not cleared";
        string time = best >= 0f ? Results.Format(best) : "--:--";
        return title + "   " + mark + "   Best " + time + "\n" + blurb + "\n";
    }

    public void LevelA()
    {
        AudioBus.Play2D("ui", 0.4f);
        SceneFade.Load(levelA);
    }

    public void LevelB()
    {
        AudioBus.Play2D("ui", 0.4f);
        SceneFade.Load(levelB);
    }

    public void LevelC()
    {
        AudioBus.Play2D("ui", 0.4f);
        SceneFade.Load(levelC);
    }

    public void HubWorld()
    {
        AudioBus.Play2D("ui", 0.4f);
        SceneFade.Load(hubWorld);
    }
}
