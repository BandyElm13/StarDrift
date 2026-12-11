using UnityEngine;
using UnityEngine.SceneManagement;

public class CompanionAI : MonoBehaviour
{
    [SerializeField] float speed = 2.5f;
    enum CompanionState { Follow, Heal, Idle }
    CompanionState currentState = CompanionState.Idle;

    Transform player;
    PlayerStats stats;
    GravityChange gravity;
    CartoonEyes eyes;

    [SerializeField] float followRange = 20f;
    [SerializeField] float healRange = 2f;
    [SerializeField] float healAmount = 10f;
    [SerializeField] float healDelay = 5f;
    float healTimer;
    float bob;
    float supportTimer;
    bool hasGun;
    Vector3 restScale;

    void Start()
    {
        var found = GameObject.FindGameObjectWithTag("Player");
        if (found != null)
        {
            player = found.transform;
            stats = player.GetComponent<PlayerStats>();
            gravity = player.GetComponent<GravityChange>();
        }
        eyes = GetComponent<CartoonEyes>();
        if (eyes == null)
            eyes = gameObject.AddComponent<CartoonEyes>();
        restScale = transform.localScale;
        var children = GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < children.Length; i++)
        {
            if (children[i].name.ToLowerInvariant().Contains("gun"))
                hasGun = true;
        }
        StarDriftEvents.CoinCollected += Cheer;
        StarDriftEvents.BossDefeated += OnBossDown;
    }

    void OnDestroy()
    {
        StarDriftEvents.CoinCollected -= Cheer;
        StarDriftEvents.BossDefeated -= OnBossDown;
    }

    void OnBossDown(string _)
    {
        Cheer();
    }

    void Cheer()
    {
        bob = 1f;
    }

    void Update()
    {
        if (player == null)
            return;
        Vector3 up = gravity != null ? -gravity.GravityDir : Vector3.up;
        float distance = Vector3.Distance(transform.position, player.position);
        healTimer += Time.deltaTime;
        bob = Mathf.MoveTowards(bob, 0f, Time.deltaTime);
        float happy = 1f + Mathf.Sin(Time.time * 6f) * 0.08f * bob;
        transform.localScale = restScale * (1f + Mathf.Sin(Time.time * 2f) * 0.03f) * (bob > 0f ? happy : 1f);

        bool hurt = stats != null && stats.MaxHealth > 0f && stats.currentHealth < stats.MaxHealth * 0.5f;
        eyes.Angry = false;

        if (distance > followRange)
        {
            currentState = CompanionState.Idle;
            return;
        }
        if (distance <= healRange && hurt)
            currentState = CompanionState.Heal;
        else if (distance > healRange * 1.4f)
            currentState = CompanionState.Follow;

        if (currentState == CompanionState.Follow || (currentState == CompanionState.Heal && distance > healRange))
        {
            Vector3 flat = Vector3.ProjectOnPlane(transform.position - player.position, up).normalized;
            if (flat.sqrMagnitude < 0.01f)
                flat = Vector3.ProjectOnPlane(transform.right, up).normalized;
            Vector3 goal = player.position + flat * 1.6f + up * (1.1f + Mathf.Sin(Time.time * 2.4f) * 0.18f);
            Vector3 direction = goal - transform.position;
            if (Physics.Raycast(transform.position, direction.normalized, out RaycastHit hit, 0.8f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.CompareTag("Player"))
                    direction += Vector3.Cross(up, direction);
            }
            if (direction.sqrMagnitude > 0.01f)
                transform.position += direction.normalized * speed * Time.deltaTime;
        }

        Vector3 look = Vector3.ProjectOnPlane(player.position - transform.position, up);
        if (look.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look, up) * Quaternion.Euler(0f, 180f, 0f), Time.deltaTime * 8f);

        if (currentState == CompanionState.Heal && healTimer >= healDelay * SaveGame.Data.healRateMultiplier)
        {
            if (stats != null && stats.currentHealth < stats.MaxHealth)
            {
                stats.healHealth(healAmount);
                StarDriftVFX.HealLink(transform.position, player.position);
                AudioBus.Play("heal", transform.position, 0.6f, 0.55f);
            }
            healTimer = 0f;
        }

        SupportFire();
    }

    void SupportFire()
    {
        if (!hasGun || player == null)
            return;
        string scene = SceneManager.GetActiveScene().name;
        if (scene.Contains("Menu") || scene.Contains("Hub") || scene.Contains("Death") || scene.Contains("Credit"))
            return;
        supportTimer -= Time.deltaTime;
        if (supportTimer > 0f)
            return;
        EnemyStats nearest = null;
        float best = 18f;
        var enemies = FindObjectsByType<EnemyStats>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null || enemies[i].IsDying)
                continue;
            float d = Vector3.Distance(transform.position, enemies[i].transform.position);
            if (d < best)
            {
                best = d;
                nearest = enemies[i];
            }
        }
        if (nearest == null)
            return;
        supportTimer = 1.35f;
        Vector3 origin = transform.position;
        Vector3 direction = (nearest.transform.position - origin).normalized;
        var pellet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pellet.transform.position = origin + direction * 0.4f;
        pellet.transform.localScale = Vector3.one * 0.18f;
        pellet.GetComponent<SphereCollider>().isTrigger = true;
        var body = pellet.AddComponent<Rigidbody>();
        body.useGravity = false;
        var shot = pellet.AddComponent<bullet>();
        shot.Configure(bullet.Affiliation.Player, 6f, 2f);
        body.linearVelocity = direction * 18f;
        StarDriftVFX.Muzzle(origin, direction);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, followRange);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, healRange);
    }
}
