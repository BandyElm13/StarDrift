using UnityEngine;

public class bullet : MonoBehaviour
{
    public enum Affiliation
    {
        Player,
        Enemy
    }

    [SerializeField] float lifetime = 2.5f;
    [SerializeField] float damage = 10f;
    [SerializeField] Affiliation owner = Affiliation.Player;

    float age;
    bool spent;

    public Affiliation Owner => owner;

    public void Configure(Affiliation who, float amount, float life)
    {
        owner = who;
        damage = amount;
        if (life > 0f)
            lifetime = life;
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= lifetime)
            Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (spent || other == null)
            return;
        if (other.GetComponent<bullet>() != null)
            return;
        if (other.CompareTag("Gun"))
            return;

        PlayerStats player = other.GetComponent<PlayerStats>();
        if (player == null)
            player = other.GetComponentInParent<PlayerStats>();
        EnemyStats enemy = other.GetComponentInParent<EnemyStats>();

        if (player != null)
        {
            if (owner == Affiliation.Player)
                return;
            player.takeDamage(damage, transform.position, "Enemy fire");
            Hit(other, true);
            return;
        }

        if (enemy != null)
        {
            if (owner == Affiliation.Enemy)
                return;
            enemy.TakeDamage(damage, transform.position);
            StarDriftEvents.RaiseEnemyHit();
            if (SaveGame.Data.damageNumbers)
                DamageNumber.Spawn(other.bounds.center, damage);
            Hit(other, true);
            return;
        }

        if (other.isTrigger)
            return;
        Hit(other, false);
    }

    void Hit(Collider other, bool flesh)
    {
        if (spent)
            return;
        spent = true;
        Vector3 normal = (transform.position - other.bounds.center).normalized;
        StarDriftVFX.Impact(transform.position, normal, flesh);
        if (flesh && owner == Affiliation.Player)
            AudioBus.Play("hit", transform.position, 0.8f, 0.45f);
        Destroy(gameObject);
    }
}
