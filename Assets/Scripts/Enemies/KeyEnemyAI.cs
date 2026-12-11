using UnityEngine;
using UnityEngine.AI;

public class KeyEnemyAI : MonoBehaviour
{
    enum KeyEnemyState { Idle, Run }

    [SerializeField] float SpotRange = 30f;
    [SerializeField] float fleedistance = 15f;
    [SerializeField] float rate = 0.35f;

    KeyEnemyState currentState = KeyEnemyState.Idle;
    Transform player;
    EnemyStats stats;
    NavMeshAgent agent;
    CartoonEyes eyes;
    float timer;
    Transform gem;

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
        if (agent != null)
        {
            agent.updateRotation = true;
            if (stats != null)
                agent.speed = stats.speed * 1.25f;
        }
        gem = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
        gem.name = "Carried Key";
        gem.SetParent(transform, false);
        gem.localPosition = new Vector3(0f, 1.2f, 0.4f);
        gem.localScale = new Vector3(0.18f, 0.35f, 0.08f);
        var col = gem.GetComponent<Collider>();
        if (col != null)
            Destroy(col);
        StarDriftLook.ApplyEnergy(gem.gameObject, StarDriftWidgets.Gold);
    }

    void Update()
    {
        if (player == null || (stats != null && stats.IsDying))
        {
            if (gem != null && stats != null && stats.IsDying)
                gem.gameObject.SetActive(false);
            return;
        }
        float distance = Vector3.Distance(transform.position, player.position);
        timer -= Time.deltaTime;
        eyes.Angry = distance <= SpotRange;
        if (distance <= SpotRange)
            currentState = KeyEnemyState.Run;
        else if (currentState == KeyEnemyState.Run)
        {
            currentState = KeyEnemyState.Idle;
            if (agent != null && agent.isOnNavMesh)
                agent.ResetPath();
        }
        if (currentState == KeyEnemyState.Run && timer <= 0f)
        {
            Flee();
            timer = rate;
        }
    }

    void Flee()
    {
        if (agent == null || player == null)
            return;
        Vector3 away = (transform.position - player.position).normalized;
        Vector3 best = transform.position + away * fleedistance;
        float bestScore = -1f;
        for (int i = 0; i < 8; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 45f, 0f) * away;
            Vector3 candidate = transform.position + dir * fleedistance;
            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, fleedistance, NavMesh.AllAreas))
                continue;
            float score = Vector3.Distance(hit.position, player.position);
            NavMeshPath path = new NavMeshPath();
            if (agent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete)
                score += 4f;
            else
                score -= 6f;
            if (score > bestScore)
            {
                bestScore = score;
                best = hit.position;
            }
        }
        if (agent.isOnNavMesh)
            agent.SetDestination(best);
    }
}
