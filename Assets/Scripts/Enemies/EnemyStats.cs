using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyStats : MonoBehaviour
{
    [SerializeField] public float maxhealth = 100f;
    public float currentHealth;
    public float enemyDamage = 20f;
    public float speed = 2.5f;
    [SerializeField] Slider EnemySLider;

    public bool IsDying { get; private set; }
    readonly List<Renderer> renderers = new List<Renderer>();
    MaterialPropertyBlock block;
    Canvas barCanvas;
    float flash;

    void Awake()
    {
        block = new MaterialPropertyBlock();
        GetComponentsInChildren(true, renderers);
        if (EnemySLider != null)
            barCanvas = EnemySLider.GetComponentInParent<Canvas>();
    }

    void Start()
    {
        currentHealth = maxhealth;
        if (EnemySLider != null)
        {
            EnemySLider.maxValue = maxhealth;
            EnemySLider.value = currentHealth;
        }
    }

    void LateUpdate()
    {
        if (flash > 0f)
        {
            flash -= Time.deltaTime * 4f;
            Paint(Mathf.Clamp01(flash), 0f);
        }
        Billboard();
    }

    public void TakeDamage(float amount)
    {
        TakeDamage(amount, transform.position + transform.forward);
    }

    public void TakeDamage(float amount, Vector3 source)
    {
        if (IsDying || amount <= 0f)
            return;
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxhealth);
        if (EnemySLider != null)
            EnemySLider.value = currentHealth;
        flash = 1f;
        Paint(1f, 0f);
        Vector3 push = transform.position - source;
        push.y *= 0.25f;
        if (push.sqrMagnitude > 0.001f)
        {
            push.Normalize();
            var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                agent.Move(push * 0.35f);
            else
                transform.position += push * 0.28f;
        }
        AudioBus.Play("hit", transform.position, 1f, 0.4f);
        StarDriftVFX.Impact(transform.position, push, true);
        if (currentHealth <= 0f)
            Die();
    }

    public void MarkDying()
    {
        IsDying = true;
    }

    void Die()
    {
        if (IsDying)
            return;
        var boss = GetComponent<BossController>();
        if (boss != null)
        {
            boss.BeginDeath();
            return;
        }
        StartCoroutine(DieRoutine());
    }

    public void FinishDeath()
    {
        if (!IsDying)
            IsDying = true;
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        IsDying = true;
        var key = GetComponent<EnemyDieKeySpawnOrSomething>();
        if (key != null)
            key.spawnKey();
        AudioBus.Play("enemyDie", transform.position, 1f, 0.7f);
        float t = 0f;
        while (t < 0.55f)
        {
            t += Time.deltaTime;
            Paint(1f - t, t / 0.55f);
            yield return null;
        }
        StarDriftVFX.Death(transform.position, new Color(1f, 0.45f, 0.55f));
        gameObject.SetActive(false);
    }

    void Paint(float flashAmount, float dissolve)
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            if (renderers[i] == null)
                continue;
            renderers[i].GetPropertyBlock(block);
            block.SetFloat("_FlashAmount", flashAmount);
            block.SetFloat("_Dissolve", dissolve);
            renderers[i].SetPropertyBlock(block);
        }
    }

    void Billboard()
    {
        if (barCanvas == null)
            return;
        Transform player = StarDriftActors.Player;
        float distance = player != null ? Vector3.Distance(transform.position, player.position) : 999f;
        bool show = currentHealth < maxhealth - 0.5f && distance < 22f && !IsDying;
        barCanvas.enabled = show;
        if (!show || Camera.main == null)
            return;
        Vector3 up = Vector3.up;
        if (player != null)
        {
            var gravity = player.GetComponent<GravityChange>();
            if (gravity != null)
                up = -gravity.GravityDir;
        }
        Vector3 toCam = Camera.main.transform.position - barCanvas.transform.position;
        if (toCam.sqrMagnitude > 0.001f)
            barCanvas.transform.rotation = Quaternion.LookRotation(-toCam, up);
    }
}
