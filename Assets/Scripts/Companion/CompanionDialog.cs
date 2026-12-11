using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CompanionDialog : MonoBehaviour
{
    [SerializeField] float criticalHealth = 50f;
    public PlayerStats ps;
    [SerializeField] TMP_Text humpheysText;

    readonly Queue<string> pending = new Queue<string>();
    string current = "";
    int visible;
    float typeTimer;
    float holdTimer;
    bool lowHealthSpoken;
    bool typing;

    const string Intro = "Thank goodness you're awake. After that defeat I thought you were done... anyway, let's get moving.";
    const string Controls = "Hold Left Shift with W to sprint. WASD to move. Space to jump. Left click to shoot. R to reload.";
    const string Gravity = "You can shift gravity by holding Right Mouse and pressing E while looking in the direction you want to fall.";
    const string Injured = "Oh no, you are injured. I will heal you right away.";
    const string Coin = "You got a T-Coin. We'll need a stack of those before the next gate opens.";

    void OnEnable()
    {
        StarDriftEvents.Speech += OnSpeech;
        StarDriftEvents.CoinCollected += OnCoin;
        StarDriftEvents.GravityShifted += OnGravity;
    }

    void OnDisable()
    {
        StarDriftEvents.Speech -= OnSpeech;
        StarDriftEvents.CoinCollected -= OnCoin;
        StarDriftEvents.GravityShifted -= OnGravity;
    }

    void OnSpeech(string line)
    {
        Enqueue(line);
    }

    void Start()
    {
        if (ps == null && StarDriftActors.Player != null)
            ps = StarDriftActors.Player.GetComponent<PlayerStats>();
        string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (scene.Contains("tutorial-Part1") && !SaveGame.Data.introShown)
        {
            SaveGame.Data.introShown = true;
            SaveGame.Write();
            StarDriftEvents.Say(Intro);
            StarDriftEvents.Say(Controls);
        }
    }

    void Update()
    {
        if (ps == null && StarDriftActors.Player != null)
            ps = StarDriftActors.Player.GetComponent<PlayerStats>();

        if (ps != null && ps.currentHealth < criticalHealth && ps.currentHealth > 0f)
        {
            if (!lowHealthSpoken)
            {
                lowHealthSpoken = true;
                Say(Injured);
            }
        }
        else
        {
            lowHealthSpoken = false;
        }

        if (StarDriftInput.DialogControls)
            StarDriftEvents.Say(Controls);
        else if (StarDriftInput.DialogGravity)
            StarDriftEvents.Say(Gravity);
        else if (StarDriftInput.DialogClear)
        {
            pending.Clear();
            current = "";
            visible = 0;
            typing = false;
            Publish("");
        }

        if (!typing && pending.Count > 0)
        {
            current = pending.Dequeue();
            visible = 0;
            typing = true;
            typeTimer = 0f;
            holdTimer = 4.2f;
        }

        if (!typing)
            return;

        typeTimer -= Time.deltaTime;
        if (typeTimer <= 0f && visible < current.Length)
        {
            visible++;
            typeTimer = 0.02f;
            Publish(current.Substring(0, visible));
        }
        if (visible >= current.Length)
        {
            holdTimer -= Time.deltaTime;
            if (holdTimer <= 0f)
            {
                typing = false;
                if (pending.Count == 0)
                    Publish("");
            }
        }
    }

    void OnCoin()
    {
        if (SaveGame.Data.firstCoin)
            return;
        SaveGame.Data.firstCoin = true;
        SaveGame.Write();
        StarDriftEvents.Say(Coin);
    }

    void OnGravity()
    {
        // GravityChange already speaks the first-time hint.
    }

    public void Say(string line)
    {
        StarDriftEvents.Say(line);
    }

    void Enqueue(string line)
    {
        if (string.IsNullOrEmpty(line))
            return;
        if (pending.Count > 4)
            return;
        pending.Enqueue(line);
    }

    void Publish(string text)
    {
        if (humpheysText != null)
            humpheysText.text = text;
    }
}
