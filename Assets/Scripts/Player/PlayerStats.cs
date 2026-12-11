using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    public float currentHealth;
    public float playerDamage = 10f;
    [SerializeField] private Slider healthBar;
    [SerializeField] private string dead;

    public float MaxHealth => maxHealth;
    public Slider HealthSlider => healthBar;
    public static float DeathFade { get; private set; }

    float invuln;
    bool dying;
    float heartTimer;
    string pendingCause = "Unknown";

    void Start()
    {
        if (maxHealth > 5f)
            maxHealth += SaveGame.Data.bonusHealth;
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
        DeathFade = 0f;
    }

    void Update()
    {
        if (invuln > 0f)
            invuln -= Time.deltaTime;
        if (dying)
            return;
        if (currentHealth <= 0f)
            StartCoroutine(Die());

        if (maxHealth > 0f && currentHealth / maxHealth <= 0.3f && currentHealth > 0f)
        {
            heartTimer -= Time.deltaTime;
            if (heartTimer <= 0f)
            {
                AudioBus.Play2D("heart", 0.35f);
                heartTimer = Mathf.Lerp(0.95f, 0.4f, 1f - currentHealth / maxHealth);
            }
        }
    }

    public void takeDamage(float amount)
    {
        takeDamage(amount, transform.position + transform.forward, "Unknown");
    }

    public void takeDamage(float amount, Vector3 sourcePosition, string cause)
    {
        if (dying || amount <= 0f)
            return;
        bool lethal = amount >= maxHealth;
        if (invuln > 0f && !lethal)
            return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        if (healthBar != null)
            healthBar.value = currentHealth;
        pendingCause = string.IsNullOrEmpty(cause) ? "Unknown" : cause;
        GameSession.DeathCause = pendingCause;
        invuln = lethal ? 0f : 0.55f;
        CameraFeel.AddShake(lethal ? 0.8f : 0.35f);
        AudioBus.Play("hurt", transform.position, 0.1f, 0.7f);
        StarDriftEvents.RaiseDamaged(sourcePosition - transform.position);
        if (currentHealth <= 0f)
            StartCoroutine(Die());
    }

    public void healHealth(float amount)
    {
        if (dying)
            return;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        if (healthBar != null)
            healthBar.value = currentHealth;
    }

    IEnumerator Die()
    {
        if (dying)
            yield break;
        dying = true;
        SaveGame.Data.deaths++;
        SaveGame.Write();
        float t = 0f;
        while (t < 0.7f)
        {
            t += Time.unscaledDeltaTime;
            DeathFade = Mathf.Clamp01(t / 0.7f);
            yield return null;
        }
        string scene = string.IsNullOrEmpty(dead) ? "DeathScrean" : dead;
        SceneFade.Load(scene);
    }
}
