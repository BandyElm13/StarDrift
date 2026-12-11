using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudPresenter : MonoBehaviour
{
    RectTransform gravityArrow;
    Image healthTrail;
    Image reloadRing;
    Image hitMarker;
    Image damageWedge;
    TextMeshProUGUI subtitle;
    TextMeshProUGUI bossName;
    Image bossFill;
    Image bossBack;
    float bossShown;
    float subtitleTimer;
    float hitTimer;
    float damageTimer;
    float damageAngle;
    float trail = 1f;
    string levelCard;
    float cardTimer;
    TextMeshProUGUI cardLabel;
    TextMeshProUGUI dareLabel;
    Slider health;
    TextMeshProUGUI ammo;
    TextMeshProUGUI coins;
    Vector3 coinScale = Vector3.one;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, _) =>
        {
            if (!GameSession.IsGameplay(scene.name))
                return;
            if (FindAnyObjectByType<HudPresenter>() == null)
            {
                var canvas = StarDriftWidgets.ScreenCanvas("StarDrift HUD", 20);
                canvas.gameObject.AddComponent<HudPresenter>().Build(canvas.transform, scene.name);
            }
        };
    }

    void Build(Transform parent, string scene)
    {
        var arrow = new GameObject("Gravity").AddComponent<Image>();
        arrow.transform.SetParent(parent, false);
        arrow.sprite = StarDriftWidgets.White;
        arrow.color = StarDriftWidgets.Aqua;
        gravityArrow = arrow.rectTransform;
        gravityArrow.anchorMin = gravityArrow.anchorMax = new Vector2(0.06f, 0.12f);
        gravityArrow.sizeDelta = new Vector2(8f, 36f);
        gravityArrow.pivot = new Vector2(0.5f, 0f);

        var trailGo = new GameObject("Health Trail").AddComponent<Image>();
        trailGo.transform.SetParent(parent, false);
        trailGo.sprite = StarDriftWidgets.White;
        trailGo.color = new Color(0.85f, 0.2f, 0.25f, 0.85f);
        trailGo.rectTransform.anchorMin = new Vector2(0.02f, 0.9f);
        trailGo.rectTransform.anchorMax = new Vector2(0.22f, 0.94f);
        trailGo.rectTransform.offsetMin = Vector2.zero;
        trailGo.rectTransform.offsetMax = Vector2.zero;
        healthTrail = trailGo;

        reloadRing = new GameObject("Reload").AddComponent<Image>();
        reloadRing.transform.SetParent(parent, false);
        reloadRing.sprite = StarDriftWidgets.White;
        reloadRing.color = StarDriftWidgets.Violet;
        reloadRing.type = Image.Type.Filled;
        reloadRing.fillMethod = Image.FillMethod.Radial360;
        reloadRing.rectTransform.anchorMin = reloadRing.rectTransform.anchorMax = new Vector2(0.9f, 0.08f);
        reloadRing.rectTransform.sizeDelta = new Vector2(36f, 36f);
        reloadRing.enabled = false;

        hitMarker = new GameObject("Hit").AddComponent<Image>();
        hitMarker.transform.SetParent(parent, false);
        hitMarker.sprite = StarDriftWidgets.White;
        hitMarker.color = Color.white;
        hitMarker.rectTransform.anchorMin = hitMarker.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        hitMarker.rectTransform.sizeDelta = new Vector2(18f, 4f);
        hitMarker.enabled = false;

        damageWedge = new GameObject("Damage Dir").AddComponent<Image>();
        damageWedge.transform.SetParent(parent, false);
        damageWedge.sprite = StarDriftWidgets.White;
        damageWedge.color = StarDriftWidgets.Danger;
        damageWedge.rectTransform.anchorMin = damageWedge.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        damageWedge.rectTransform.sizeDelta = new Vector2(14f, 48f);
        damageWedge.rectTransform.anchoredPosition = new Vector2(0f, 70f);
        damageWedge.enabled = false;

        subtitle = StarDriftWidgets.Label(parent, "", 28f, new Color(0.9f, 0.8f, 1f));
        subtitle.rectTransform.anchorMin = new Vector2(0.2f, 0.08f);
        subtitle.rectTransform.anchorMax = new Vector2(0.8f, 0.2f);
        subtitle.alignment = TMPro.TextAlignmentOptions.Center;

        bossBack = new GameObject("Boss Back").AddComponent<Image>();
        bossBack.transform.SetParent(parent, false);
        bossBack.sprite = StarDriftWidgets.White;
        bossBack.color = new Color(0.05f, 0.02f, 0.08f, 0.85f);
        bossBack.rectTransform.anchorMin = new Vector2(0.25f, 0.9f);
        bossBack.rectTransform.anchorMax = new Vector2(0.75f, 0.95f);
        bossBack.rectTransform.offsetMin = Vector2.zero;
        bossBack.rectTransform.offsetMax = Vector2.zero;
        bossFill = new GameObject("Boss Fill").AddComponent<Image>();
        bossFill.transform.SetParent(bossBack.transform, false);
        bossFill.sprite = StarDriftWidgets.White;
        bossFill.color = StarDriftWidgets.Danger;
        bossFill.rectTransform.anchorMin = Vector2.zero;
        bossFill.rectTransform.anchorMax = Vector2.one;
        bossFill.rectTransform.offsetMin = new Vector2(4, 4);
        bossFill.rectTransform.offsetMax = new Vector2(-4, -4);
        bossName = StarDriftWidgets.Label(bossBack.transform, "", 22f, Color.white);
        bossBack.enabled = false;
        bossFill.enabled = false;
        bossName.enabled = false;

        cardLabel = StarDriftWidgets.Label(parent, "", 42f, StarDriftWidgets.Gold);
        cardLabel.fontStyle = FontStyles.Bold;
        cardLabel.rectTransform.anchorMin = new Vector2(0.2f, 0.4f);
        cardLabel.rectTransform.anchorMax = new Vector2(0.8f, 0.6f);
        levelCard = GameSession.PrettyName(scene);
        cardTimer = GameSession.IsLevel(scene) ? 2.6f : 0f;

        dareLabel = StarDriftWidgets.Label(parent, "", 26f, StarDriftWidgets.Danger);
        dareLabel.rectTransform.anchorMin = new Vector2(0.4f, 0.82f);
        dareLabel.rectTransform.anchorMax = new Vector2(0.6f, 0.88f);

        StarDriftEvents.Speech += OnSpeech;
        StarDriftEvents.EnemyHit += OnEnemyHit;
        StarDriftEvents.PlayerDamaged += OnDamaged;
        StarDriftEvents.CoinCollected += OnCoin;
        StarDriftEvents.BossIntro += OnBossIntro;
    }

    void OnDestroy()
    {
        StarDriftEvents.Speech -= OnSpeech;
        StarDriftEvents.EnemyHit -= OnEnemyHit;
        StarDriftEvents.PlayerDamaged -= OnDamaged;
        StarDriftEvents.CoinCollected -= OnCoin;
        StarDriftEvents.BossIntro -= OnBossIntro;
    }

    void OnEnemyHit() => hitTimer = 0.12f;

    void OnDamaged(float angle)
    {
        damageTimer = 0.45f;
        damageAngle = angle;
    }

    void OnCoin() => coinScale = Vector3.one * 1.35f;

    void OnBossIntro(string name)
    {
        bossShown = 999f;
        if (bossName != null)
            bossName.text = name;
    }

    void OnSpeech(string line)
    {
        if (subtitle == null)
            return;
        subtitle.text = line;
        subtitleTimer = 4.5f;
    }

    void Update()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var gravity = player != null ? player.GetComponent<GravityChange>() : null;
        var cam = Camera.main;
        if (gravityArrow != null && gravity != null && cam != null)
        {
            Vector3 local = cam.transform.InverseTransformDirection(gravity.GravityDir);
            float angle = Mathf.Atan2(local.x, -local.y) * Mathf.Rad2Deg;
            gravityArrow.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        if (health == null)
            health = FindHealth();
        if (health != null)
        {
            float target = health.maxValue <= 0f ? 0f : health.value / health.maxValue;
            trail = Mathf.MoveTowards(trail, target, Time.deltaTime * 0.35f);
            if (healthTrail != null)
                healthTrail.rectTransform.anchorMax = new Vector2(Mathf.Lerp(0.02f, 0.22f, trail), 0.94f);
        }

        var gun = FindAnyObjectByType<shoot>();
        if (gun != null)
        {
            if (ammo == null)
                ammo = gun.AmmoLabel;
            if (ammo != null)
                ammo.color = gun.LowAmmo ? StarDriftWidgets.Danger : new Color(0.65f, 0.75f, 1f);
            if (reloadRing != null)
            {
                reloadRing.enabled = gun.IsReloading;
                reloadRing.fillAmount = gun.IsReloading ? 1f - gun.Reload01 : 0f;
            }
        }

        if (coins == null)
            coins = FindCoinLabel();
        if (coins != null)
        {
            coinScale = Vector3.Lerp(coinScale, Vector3.one, Time.deltaTime * 6f);
            coins.rectTransform.localScale = coinScale;
        }

        var stats = player != null ? player.GetComponent<PlayerStats>() : null;
        if (dareLabel != null)
        {
            bool dare = stats != null && stats.MaxHealth <= 1.5f;
            dareLabel.text = dare ? "DARE DEVIL  ·  1 HP" : "";
        }

        cardTimer -= Time.deltaTime;
        if (cardLabel != null)
        {
            cardLabel.text = cardTimer > 0f ? levelCard : "";
            cardLabel.alpha = Mathf.Clamp01(cardTimer);
        }

        subtitleTimer -= Time.deltaTime;
        if (subtitle != null && subtitleTimer <= 0f)
            subtitle.text = "";

        hitTimer -= Time.deltaTime;
        if (hitMarker != null)
            hitMarker.enabled = hitTimer > 0f;

        damageTimer -= Time.deltaTime;
        if (damageWedge != null)
        {
            damageWedge.enabled = damageTimer > 0f;
            damageWedge.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -damageAngle);
            damageWedge.color = new Color(0.95f, 0.25f, 0.32f, Mathf.Clamp01(damageTimer * 2f));
        }

        UpdateBoss();
    }

    void UpdateBoss()
    {
        BossController boss = null;
        var bosses = FindObjectsByType<BossController>(FindObjectsSortMode.None);
        float best = 0f;
        for (int i = 0; i < bosses.Length; i++)
        {
            if (bosses[i] == null || !bosses[i].isActiveAndEnabled || bosses[i].Stats == null)
                continue;
            if (!bosses[i].Introduced)
                continue;
            if (bosses[i].Stats.currentHealth > best)
            {
                best = bosses[i].Stats.currentHealth;
                boss = bosses[i];
            }
        }

        bool show = boss != null && boss.Stats.currentHealth > 0f;
        if (bossBack != null) bossBack.enabled = show;
        if (bossFill != null) bossFill.enabled = show;
        if (bossName != null) bossName.enabled = show;
        if (!show || boss.Stats.maxhealth <= 0f)
            return;
        bossName.text = boss.DisplayName;
        float ratio = boss.Stats.currentHealth / boss.Stats.maxhealth;
        bossFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
        bossShown += Time.deltaTime;
    }

    static Slider FindHealth()
    {
        var stats = FindAnyObjectByType<PlayerStats>();
        return stats != null ? stats.HealthSlider : null;
    }

    static TextMeshProUGUI FindCoinLabel()
    {
        var inventory = FindAnyObjectByType<PlayerInventory>();
        return inventory != null ? inventory.CoinLabel : null;
    }
}
