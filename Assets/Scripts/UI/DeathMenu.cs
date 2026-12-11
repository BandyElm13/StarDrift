using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathMenu : MonoBehaviour
{
    [SerializeField] string backToHub = "StarDriftHub";
    [SerializeField] string backToMainMenu;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        var canvas = StarDriftWidgets.ScreenCanvas("Death Overlay", 60);
        var panel = StarDriftWidgets.Panel(canvas.transform, new Vector2(0.25f, 0.18f), new Vector2(0.75f, 0.82f), new Color(0.08f, 0.02f, 0.04f, 0.94f));
        var layout = panel.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.spacing = 12f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.padding = new RectOffset(24, 24, 24, 24);
        string cause = string.IsNullOrEmpty(GameSession.DeathCause) ? "You fell." : GameSession.DeathCause;
        StarDriftWidgets.Label(panel, "You Are Dead", 48f, StarDriftWidgets.Danger);
        StarDriftWidgets.Label(panel, "Cause   " + cause
            + "\nTime   " + Results.Format(GameSession.Elapsed)
            + "\nT-Coins   " + PlayerInventory.T_Coins
            + "\nDeaths   " + SaveGame.Data.deaths, 26f, Color.white);
        StarDriftWidgets.Button(panel, "Retry Level", Retry);
        StarDriftWidgets.Button(panel, "Hub", () => SceneFade.Load(string.IsNullOrEmpty(backToHub) ? "StarDriftHub" : backToHub));
        StarDriftWidgets.Button(panel, "Main Menu", () => SceneFade.Load(string.IsNullOrEmpty(backToMainMenu) ? "StarDrift Menu" : backToMainMenu));
    }

    public void restartGame()
    {
        SceneFade.Load(string.IsNullOrEmpty(backToHub) ? "StarDriftHub" : backToHub);
    }

    public void BackToMenu()
    {
        SceneFade.Load(string.IsNullOrEmpty(backToMainMenu) ? "StarDrift Menu" : backToMainMenu);
    }

    void Retry()
    {
        string scene = GameSession.LastGameplayScene;
        if (string.IsNullOrEmpty(scene))
            restartGame();
        else
            SceneFade.Load(scene);
    }
}
