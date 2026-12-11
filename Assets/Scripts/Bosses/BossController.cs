using System.Collections;
using UnityEngine;

public enum BossKind
{
    Charger,
    Summoner,
    Artillery,
    DarkLord
}

public class BossController : MonoBehaviour
{
    public PlayerStats ps;
    public EnemyStats es;
    [SerializeField] GameObject hitBox;
    [SerializeField] GameObject GunArmLeft;
    [SerializeField] GameObject GunArmRight;
    [SerializeField] GameObject Bullet;

    [SerializeField] float chaseRange = 10f;
    [SerializeField] float attackRange = 10f;
    [SerializeField] float attackDelay = 1f;
    [SerializeField] float shootRange = 8f;
    [SerializeField] float shootDelay = 2f;
    [SerializeField] float bulletSpeed = 10f;

    float attackTimer;
    float shootTimer;
    float abilityTimer;
    int phase = 1;
    int minions;
    bool introduced;
    bool dying;
    Transform player;
    CartoonEyes eyes;

    public EnemyStats Stats => es;
    public bool Introduced => introduced;
    public string DisplayName { get; private set; }
    protected virtual BossKind Kind => BossKind.Charger;

    void Start()
    {
        var found = GameObject.FindGameObjectWithTag("Player");
        if (found != null)
            player = found.transform;
        if (es == null)
            es = GetComponent<EnemyStats>();
        ps = GetComponent<PlayerStats>();
        if (hitBox != null)
            hitBox.SetActive(true);
        eyes = GetComponent<CartoonEyes>();
        if (eyes == null)
            eyes = gameObject.AddComponent<CartoonEyes>();
        DisplayName = CleanName(gameObject.name);
        effectiveShoot = Mathf.Max(shootRange, attackRange + 6f);
    }

    float effectiveShoot;

    void Update()
    {
        if (player == null || es == null || es.IsDying || dying)
            return;
        float distance = Vector3.Distance(transform.position, player.position);
        attackTimer -= Time.deltaTime;
        shootTimer -= Time.deltaTime;
        abilityTimer -= Time.deltaTime;
        int nextPhase = es.currentHealth <= es.maxhealth * 0.33f ? 3 : es.currentHealth <= es.maxhealth * 0.66f ? 2 : 1;
        if (nextPhase != phase && introduced)
        {
            phase = nextPhase;
            StartCoroutine(PhaseFlash());
        }
        else
        {
            phase = nextPhase;
        }

        if (distance > chaseRange)
            return;
        if (!introduced)
            Introduce();

        eyes.Angry = true;
        if (distance > attackRange)
            StepToward();
        FacePlayer();

        if (distance <= effectiveShoot && shootTimer <= 0f)
        {
            PatternShot();
            shootTimer = shootDelay / (phase == 3 ? 1.6f : 1f);
        }
        if (distance <= attackRange && attackTimer <= 0f)
        {
            Melee();
            attackTimer = attackDelay;
        }
        if (abilityTimer <= 0f)
        {
            Ability();
            abilityTimer = phase == 3 ? 4.5f : 7f;
        }
    }

    void Introduce()
    {
        introduced = true;
        AudioBus.Play("roar", transform.position, 0.6f, 1f);
        StarDriftEvents.RaiseBossIntro(DisplayName);
        StarDriftEvents.Say(DisplayName + " blocks the way.");
        if (!SaveGame.Data.firstBoss)
        {
            SaveGame.Data.firstBoss = true;
            SaveGame.Write();
        }
    }

    void StepToward()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        float speed = es.speed * (phase == 3 ? 1.25f : 1f);
        transform.position += direction * speed * Time.deltaTime;
    }

    void FacePlayer()
    {
        Vector3 look = player.position - transform.position;
        look.y = 0f;
        if (look.sqrMagnitude < 0.001f)
            return;
        Quaternion facing = Quaternion.LookRotation(look) * Quaternion.Euler(0f, -90f, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, facing, Time.deltaTime * 4f);
    }

    void Melee()
    {
        var victim = player.GetComponent<PlayerStats>();
        if (victim != null)
            victim.takeDamage(es.enemyDamage, transform.position, DisplayName);
    }

    void PatternShot()
    {
        if (Kind == BossKind.Artillery && phase >= 2)
        {
            Spiral();
            return;
        }
        if (Kind == BossKind.DarkLord && phase >= 2)
        {
            Barrage();
            return;
        }
        ShootFromArms();
    }

    void ShootFromArms()
    {
        if (GunArmLeft != null)
            FireBullet(GunArmLeft.transform, (player.position - GunArmLeft.transform.position).normalized, 0f);
        if (GunArmRight != null)
            FireBullet(GunArmRight.transform, (player.position - GunArmRight.transform.position).normalized, 0f);
        if (GunArmLeft == null && GunArmRight == null)
            FireBullet(transform, (player.position - transform.position).normalized, 0f);
    }

    void Spiral()
    {
        for (int i = 0; i < 8; i++)
        {
            float angle = i * 45f + Time.time * 40f;
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            FireBullet(transform, dir, 0f);
        }
    }

    void Barrage()
    {
        Vector3 to = (player.position - transform.position).normalized;
        for (int i = -2; i <= 2; i++)
            FireBullet(transform, Quaternion.Euler(0f, i * 12f, 0f) * to, i * 0.05f);
    }

    void FireBullet(Transform origin, Vector3 direction, float delay)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;
        StartCoroutine(FireAfter(origin, direction.normalized, delay));
    }

    IEnumerator FireAfter(Transform origin, Vector3 direction, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);
        if (origin == null)
            yield break;
        GameObject projectile = Bullet != null
            ? Instantiate(Bullet, origin.position, Quaternion.LookRotation(direction))
            : CreatePellet(origin.position, direction);
        var shot = projectile.GetComponent<bullet>();
        if (shot != null)
            shot.Configure(bullet.Affiliation.Enemy, 18f, 5f);
        var body = projectile.GetComponent<Rigidbody>();
        if (body != null)
            body.linearVelocity = direction * bulletSpeed;
    }

    static GameObject CreatePellet(Vector3 position, Vector3 direction)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.transform.position = position;
        go.transform.rotation = Quaternion.LookRotation(direction);
        go.transform.localScale = Vector3.one * 0.35f;
        go.GetComponent<SphereCollider>().isTrigger = true;
        var body = go.AddComponent<Rigidbody>();
        body.useGravity = false;
        go.AddComponent<bullet>();
        return go;
    }

    void Ability()
    {
        switch (Kind)
        {
            case BossKind.Charger:
                StartCoroutine(Charge());
                break;
            case BossKind.Summoner:
                if (phase >= 2)
                    Summon("Tank Minion", false);
                else
                    Slam();
                break;
            case BossKind.Artillery:
                if (phase >= 2)
                    Summon("Flying Minion", true);
                else
                    Spiral();
                break;
            case BossKind.DarkLord:
                if (phase >= 2)
                    TwistGravity();
                else
                    Teleport();
                break;
        }
    }

    IEnumerator Charge()
    {
        Vector3 target = player != null ? player.position : transform.position;
        StarDriftEvents.Say(DisplayName + " is charging!");
        yield return new WaitForSeconds(0.55f);
        float t = 0f;
        Vector3 start = transform.position;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, target, t / 0.35f);
            yield return null;
        }
        if (player != null && Vector3.Distance(transform.position, player.position) < 2.2f)
            Melee();
    }

    void Slam()
    {
        StarDriftVFX.GravityRing(transform.position, Vector3.up);
        if (player != null && Vector3.Distance(transform.position, player.position) < 7f)
        {
            var victim = player.GetComponent<PlayerStats>();
            if (victim != null)
                victim.takeDamage(es.enemyDamage * 0.8f, transform.position, DisplayName + " slam");
        }
        AudioBus.Play("gravity", transform.position, 0.5f, 0.6f);
    }

    void Summon(string minionName, bool flying)
    {
        if (minions >= 3)
            return;
        minions++;
        Vector3 spot = transform.position + transform.right * (minions % 2 == 0 ? 2.5f : -2.5f);
        var body = GameObject.CreatePrimitive(flying ? PrimitiveType.Sphere : PrimitiveType.Capsule);
        body.name = minionName;
        body.tag = "Enemy";
        body.transform.position = spot + Vector3.up;
        var stats = body.AddComponent<EnemyStats>();
        stats.maxhealth = flying ? 40f : 80f;
        stats.enemyDamage = 12f;
        stats.speed = flying ? 4f : 2.2f;
        if (flying)
            body.AddComponent<FlyingEnemyAI>();
        else
            body.AddComponent<EnemyAI>();
        StarDriftVFX.Pickup(spot, StarDriftWidgets.Violet);
    }

    void TwistGravity()
    {
        if (player == null)
            return;
        var gravity = player.GetComponent<GravityChange>();
        if (gravity == null)
            return;
        Vector3[] dirs = { Vector3.down, Vector3.up, Vector3.left, Vector3.right, Vector3.forward, Vector3.back };
        Vector3 pick = dirs[Random.Range(0, dirs.Length)];
        StarDriftEvents.Say("The Dark Lord twists the world!");
        if (phase >= 3)
            gravity.SetGravity(pick);
        else
        {
            var zone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            zone.name = "Gravity Zone";
            zone.transform.position = player.position;
            zone.transform.localScale = new Vector3(4f, 0.1f, 4f);
            var col = zone.GetComponent<Collider>();
            col.isTrigger = true;
            var rend = zone.GetComponent<Renderer>();
            if (rend != null)
                rend.material.color = new Color(0.6f, 0.3f, 1f, 0.4f);
            zone.AddComponent<GravityZone>().direction = pick;
            Destroy(zone, 8f);
        }
    }

    void Teleport()
    {
        if (player == null)
            return;
        Vector3 offset = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * 8f;
        StarDriftVFX.Death(transform.position, StarDriftWidgets.Violet);
        transform.position = player.position + offset;
        StarDriftVFX.Pickup(transform.position, StarDriftWidgets.Violet);
    }

    public void BeginDeath()
    {
        if (dying)
            return;
        dying = true;
        if (es != null)
            es.MarkDying();
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        AudioBus.Play("roar", transform.position, 0.4f, 1f);
        StarDriftEvents.RaiseBossDefeated(DisplayName);
        StarDriftEvents.Say(DisplayName + " falls.");
        float previous = Time.timeScale;
        Time.timeScale = 0.35f;
        float t = 0f;
        while (t < 0.6f)
        {
            t += Time.unscaledDeltaTime;
            CameraFeel.AddShake(0.2f);
            yield return null;
        }
        Time.timeScale = previous <= 0f ? 1f : previous;
        if (es != null)
            es.FinishDeath();
        else
            gameObject.SetActive(false);
    }

    IEnumerator PhaseFlash()
    {
        AudioBus.Play("roar", transform.position, 0.5f, 0.8f);
        StarDriftVFX.GravityRing(transform.position, Vector3.up);
        StarDriftEvents.Say(DisplayName + " changes phase.");
        yield return null;
    }

    static string CleanName(string raw)
    {
        if (string.IsNullOrEmpty(raw))
            return "Boss";
        return raw.Replace(" Variant", "").Replace("(Clone)", "").Trim();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, shootRange);
    }
}
