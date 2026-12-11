using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameSession
{
    public static string LastGameplayScene = "";
    public static float LevelStartUnscaled;
    public static int CoinsAtStart;
    public static string DeathCause = "";

    public static float Elapsed => Time.unscaledTime - LevelStartUnscaled;
    public static int CoinsThisRun => Mathf.Max(0, PlayerInventory.T_Coins - CoinsAtStart);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!PauseMenu.IsOpen)
            Time.timeScale = 1f;

        if (IsGameplay(scene.name))
        {
            LastGameplayScene = scene.name;
            LevelStartUnscaled = Time.unscaledTime;
            CoinsAtStart = PlayerInventory.T_Coins;
        }
    }

    public static bool IsGameplay(string scene)
    {
        if (string.IsNullOrEmpty(scene))
            return false;
        if (scene.Contains("Menu") || scene.Contains("Death") || scene.Contains("Credit") || scene == "Test")
            return false;
        return scene.Contains("Level") || scene.Contains("tutorial") || scene.Contains("Tutorial") || scene.Contains("Final") || scene.Contains("Hub");
    }

    public static bool IsLevel(string scene)
    {
        if (string.IsNullOrEmpty(scene))
            return false;
        if (scene.Contains("Menu") || scene.Contains("Hub") || scene.Contains("Death") || scene.Contains("Credit"))
            return false;
        return scene.Contains("Level") || scene.Contains("tutorial") || scene.Contains("Final");
    }

    public static string PrettyName(string scene)
    {
        if (string.IsNullOrEmpty(scene))
            return "StarDrift";
        string variant = "";
        if (scene.EndsWith("-A") || scene.EndsWith(" 1-A") || scene.Contains("-A"))
            variant = "Standard";
        else if (scene.Contains("-B"))
            variant = "Timed";
        else if (scene.Contains("-C"))
            variant = "Dare Devil";

        string name = scene;
        if (scene.Contains("tutorial-Part1")) name = "Tutorial — Awakening";
        else if (scene.Contains("tutorial-Part2")) name = "Tutorial — The Gun";
        else if (scene.Contains("Final")) name = "The Dark Lord";
        else if (scene.Contains("Hub")) name = "StarDrift Hub";
        else if (scene.Contains("Level1") || scene.Contains("Level 1")) name = "Level 1";
        else if (scene.Contains("Level2")) name = "Level 2";
        else if (scene.Contains("Level3")) name = "Level 3";
        else if (scene.Contains("Level4")) name = "Level 4";
        else if (scene.Contains("Level5")) name = "Level 5";
        else if (scene.Contains("Level6")) name = "Level 6";

        return string.IsNullOrEmpty(variant) ? name : name + " — " + variant;
    }

    public static string VariantOf(string scene)
    {
        if (scene != null && scene.Contains("-C")) return "Dare Devil";
        if (scene != null && scene.Contains("-B")) return "Timed";
        if (scene != null && (scene.Contains("-A") || scene.Contains(" 1-A"))) return "Standard";
        return "";
    }
}
