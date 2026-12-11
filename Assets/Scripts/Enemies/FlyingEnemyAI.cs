using UnityEngine;

public class FlyingEnemyAI : MonoBehaviour
{
    enum EnemyState { Idle, Chase, Attack }

    [SerializeField] float chaseRange = 10f;
    [SerializeField] float attackRange = 2f;
    [SerializeField] float attackDelay = 1f;

    EnemyState current = EnemyState.Idle;
    Transform player;
    EnemyStats stats;
    CartoonEyes eyes;
    Vector3 hoverPoint;
    float attackTimer;
    float windup;
    bool diving;
    bool warning;

    void Start()
    {
        var found = GameObject.FindGameObjectWithTag("Player");
        if (found != null)
            player = found.transform;
        stats = GetComponent<EnemyStats>();
        hoverPoint = transform.position;
        eyes = GetComponent<CartoonEyes>();
        if (eyes == null)
            eyes = gameObject.AddComponent<CartoonEyes>();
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

        Vector3 up = GravityUp();
        float distance = Vector3.Distance(transform.position, player.position);
        attackTimer -= Time.deltaTime;
        eyes.Angry = distance <= chaseRange;

        if (distance > chaseRange && !diving)
        {
            current = EnemyState.Idle;
            MoveToward(hoverPoint, up, 1f);
            return;
        }

        Vector3 hover = player.position - up * 4.5f;
        hover = Vector3.ProjectOnPlane(hover - hoverPoint, up) + hoverPoint;
        if (!diving && distance > attackRange)
        {
            current = EnemyState.Chase;
            MoveToward(hover, up, 1f);
            Face(player.position, up);
            return;
        }

        current = EnemyState.Attack;
        if (!diving && !warning && attackTimer <= 0f)
        {
            warning = true;
            windup = 0.45f;
            StarDriftVFX.GravityRing(player.position, up);
        }
        if (warning)
        {
            windup -= Time.deltaTime;
            Face(player.position, up);
            if (windup <= 0f)
            {
                warning = false;
                diving = true;
            }
            return;
        }
        if (!diving)
            return;

        Vector3 dive = (player.position - transform.position).normalized;
        float speed = (stats != null ? stats.speed : 3f) * 2.4f;
        transform.position += dive * speed * Time.deltaTime;
        Face(player.position, up);
        if (Vector3.Distance(transform.position, player.position) < 1.1f)
        {
            var playerStats = player.GetComponent<PlayerStats>();
            if (playerStats != null && stats != null)
                playerStats.takeDamage(stats.enemyDamage, transform.position, "Flying Enemy");
            diving = false;
            attackTimer = attackDelay;
            transform.position = player.position - up * 4.5f;
        }
    }

    Vector3 GravityUp()
    {
        if (player == null)
            return Vector3.up;
        var gravity = player.GetComponent<GravityChange>();
        return gravity != null ? -gravity.GravityDir : Vector3.up;
    }

    void MoveToward(Vector3 target, Vector3 up, float scale)
    {
        Vector3 delta = target - transform.position;
        if (delta.sqrMagnitude < 0.05f)
            return;
        float speed = (stats != null ? stats.speed : 3f) * scale;
        transform.position += delta.normalized * speed * Time.deltaTime;
        Face(target, up);
    }

    void Face(Vector3 target, Vector3 up)
    {
        Vector3 look = Vector3.ProjectOnPlane(target - transform.position, up);
        if (look.sqrMagnitude < 0.001f)
            return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look, up), Time.deltaTime * 6f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
