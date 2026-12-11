using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    enum Role { Standard, Speedy, Tank, Stump }
    enum EnemyState { Idle, Chase, Attack }

    [SerializeField] float chaseRange = 10f;
    [SerializeField] float attackRange = 2f;
    [SerializeField] float attackDelay = 1f;

    EnemyState current = EnemyState.Idle;
    Role role = Role.Standard;
    Transform player;
    EnemyStats stats;
    NavMeshAgent agent;
    CartoonEyes eyes;
    float attackTimer;
    float shootTimer;
    float windup;
    bool windingUp;
    void Start()
    {
        var found = GameObject.FindGameObjectWithTag("Player");
        if (found != null)
            player = found.transform;
        stats = GetComponent<EnemyStats>();
        agent = GetComponent<NavMeshAgent>();
        eyes = GetComponent<CartoonEyes>();
        if (eyes == null)
            eyes = gameObject.AddComponent<CartoonEyes>();
        role = DetectRole();
        if (agent != null)
        {
            agent.updateRotation = false;
            agent.stoppingDistance = attackRange * 0.8f;
            if (stats != null)
                agent.speed = Speed;
        }
    }

    Role DetectRole()
    {
        string n = gameObject.name.ToLowerInvariant();
        if (n.Contains("stump")) return Role.Stump;
        if (n.Contains("tank")) return Role.Tank;
        if (n.Contains("speed")) return Role.Speedy;
        return Role.Standard;
    }

    float Speed
    {
        get
        {
            float baseSpeed = stats != null ? stats.speed : 2.5f;
            if (role == Role.Speedy) return baseSpeed * 1.65f;
            if (role == Role.Tank) return baseSpeed * 0.62f;
            if (role == Role.Stump) return 0f;
            return baseSpeed;
        }
    }

    void Update()
    {
        if (player == null)
        {
            var found = GameObject.FindGameObjectWithTag("Player");
            if (found != null)
                player = found.transform;
            return;
        }
        if (stats != null && stats.IsDying)
            return;

        float distance = Vector3.Distance(transform.position, player.position);
        attackTimer -= Time.deltaTime;
        shootTimer -= Time.deltaTime;
        bool chase = distance <= (role == Role.Stump ? attackRange + 6f : chaseRange);
        eyes.Angry = chase && current != EnemyState.Idle;

        if (!chase)
        {
            current = EnemyState.Idle;
            windingUp = false;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                agent.ResetPath();
            return;
        }

        if (distance <= attackRange)
            current = EnemyState.Attack;
        else
            current = EnemyState.Chase;

        if (role != Role.Stump && current == EnemyState.Chase)
            MoveToward(FlankTarget());

        FacePlayer();

        if (role == Role.Stump && distance <= chaseRange && shootTimer <= 0f)
        {
            FirePellet();
            shootTimer = 1.4f;
        }

        if (current != EnemyState.Attack)
            return;

        if (!windingUp && attackTimer <= 0f)
        {
            windingUp = true;
            windup = role == Role.Tank ? 0.45f : 0.22f;
        }
        if (!windingUp)
            return;
        windup -= Time.deltaTime;
        if (windup > 0f)
            return;
        DealDamage();
        windingUp = false;
        attackTimer = role == Role.Speedy ? attackDelay * 0.65f : attackDelay;
    }

    Vector3 FlankTarget()
    {
        if (role != Role.Speedy || player == null)
            return player.position;
        Vector3 side = Vector3.Cross(Vector3.up, (player.position - transform.position).normalized);
        return player.position + side * 2.2f;
    }

    void MoveToward(Vector3 destination)
    {
        if (agent != null)
        {
            if (!agent.enabled)
                agent.enabled = true;
            if (!agent.isOnNavMesh)
                agent.Warp(transform.position);
            if (agent.isOnNavMesh)
            {
                agent.speed = Speed;
                agent.SetDestination(destination + Separation());
                return;
            }
        }
        Vector3 direction = destination - transform.position;
        if (PlayerOffNavPlane())
            direction = player.position - transform.position;
        if (direction.sqrMagnitude < 0.01f)
            return;
        direction.Normalize();
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, 0.8f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (!hit.collider.CompareTag("Player"))
                direction = Vector3.Cross(direction, Vector3.up);
        }
        transform.position += (direction + Separation()) * Speed * Time.deltaTime;
    }

    bool PlayerOffNavPlane()
    {
        if (agent == null || !agent.isOnNavMesh || player == null)
            return true;
        return Mathf.Abs(player.position.y - transform.position.y) > 2.5f;
    }

    Vector3 Separation()
    {
        Vector3 push = Vector3.zero;
        var others = FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
        for (int i = 0; i < others.Length; i++)
        {
            if (others[i] == null || others[i] == this)
                continue;
            Vector3 away = transform.position - others[i].transform.position;
            float d = away.magnitude;
            if (d > 0.05f && d < 1.6f)
                push += away.normalized * (1.6f - d);
        }
        return push * 0.35f;
    }

    void FacePlayer()
    {
        Vector3 look = player.position - transform.position;
        look.y = 0f;
        if (look.sqrMagnitude < 0.001f)
            return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 8f);
    }

    void DealDamage()
    {
        if (player == null)
            return;
        var playerStats = player.GetComponent<PlayerStats>();
        if (playerStats == null || stats == null)
            return;
        float amount = stats.enemyDamage * (role == Role.Tank ? 1.35f : 1f);
        playerStats.takeDamage(amount, transform.position, gameObject.name);
        if (role == Role.Tank)
        {
            var motor = player.GetComponent<PlayerController>();
            if (motor != null)
                motor.AddImpulse((player.position - transform.position).normalized * 7f);
        }
    }

    void FirePellet()
    {
        Vector3 origin = transform.position + Vector3.up * 0.8f;
        Vector3 direction = (player.position - origin).normalized;
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Stump Pellet";
        go.transform.position = origin;
        go.transform.localScale = Vector3.one * 0.28f;
        var collider = go.GetComponent<SphereCollider>();
        collider.isTrigger = true;
        var body = go.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        var shot = go.AddComponent<bullet>();
        shot.Configure(bullet.Affiliation.Enemy, stats != null ? stats.enemyDamage : 12f, 3f);
        body.linearVelocity = direction * 12f;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
