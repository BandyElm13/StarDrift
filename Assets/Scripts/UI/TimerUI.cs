using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerUI : MonoBehaviour
{
    TextMeshProUGUI timerText;
    Timer timer;
    float tick;
    bool urgent;

    void Start()
    {
        timerText = GetComponent<TextMeshProUGUI>();
        timer = FindAnyObjectByType<Timer>();
        if (timer != null)
            timer.onTimer.AddListener(OnTimerEnd);
    }

    void Update()
    {
        if (timer == null || timerText == null || !timer.timerRunning)
            return;
        int seconds = Mathf.Max(0, timer.currentTime);
        timerText.text = Results.Format(seconds);
        if (seconds <= 10)
        {
            urgent = true;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 10f);
            timerText.color = Color.Lerp(StarDriftWidgets.Gold, StarDriftWidgets.Danger, pulse);
            timerText.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 1.15f, pulse);
            tick -= Time.deltaTime;
            if (tick <= 0f)
            {
                AudioBus.Play2D("tick", 0.35f);
                tick = 1f;
            }
            var music = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            for (int i = 0; i < music.Length; i++)
            {
                if (music[i] != null && music[i].loop && music[i].clip != null && music[i].clip.length > 8f)
                    music[i].pitch = Mathf.Lerp(1f, 1.12f, 1f - seconds / 10f);
            }
        }
        else if (!urgent)
        {
            timerText.color = StarDriftWidgets.Aqua;
        }
    }

    void OnTimerEnd()
    {
        if (timerText != null)
            timerText.text = "00:00";
        GameSession.DeathCause = "Time ran out";
        SceneManager.LoadScene("DeathScrean");
    }
}
