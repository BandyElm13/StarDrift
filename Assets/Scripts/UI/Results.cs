using System.Collections;
using UnityEngine;

public class Results : MonoBehaviour
{
    public static IEnumerator Show(string scene)
    {
        var canvas = StarDriftWidgets.ScreenCanvas("Results", 80);
        canvas.gameObject.AddComponent<Results>();
        var panel = StarDriftWidgets.Panel(canvas.transform, new Vector2(0.28f, 0.22f), new Vector2(0.72f, 0.78f), StarDriftWidgets.Ink);
        StarDriftWidgets.Label(panel, "Level Clear\n" + GameSession.PrettyName(scene)
            + "\n\nTime  " + Format(GameSession.Elapsed)
            + "\nT-Coins this run  " + GameSession.CoinsThisRun
            + "\nDeaths  " + SaveGame.Data.deaths, 30f, Color.white);
        AudioBus.Play2D("pickup", 0.6f);
        float wait = 3.2f;
        while (wait > 0f)
        {
            wait -= Time.unscaledDeltaTime;
            if (StarDriftInput.AttackPressed || StarDriftInput.JumpPressed || Input.GetKeyDown(KeyCode.Return))
                break;
            yield return null;
        }
        if (canvas != null)
            Object.Destroy(canvas.gameObject);
    }

    public static string Format(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}