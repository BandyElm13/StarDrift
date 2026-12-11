using UnityEngine;

/// <summary>
/// Places a configured particle burst in the scene. Gameplay also spawns these at runtime.
/// </summary>
public class StarDriftVfxPrefab : MonoBehaviour
{
    public enum Kind
    {
        MuzzleFlash,
        ImpactSparks,
        CoinBurst,
        DeathBurst,
        GravityRing,
        PortalMotes,
        SpaceDust,
        HealSparkles,
        LaunchTrail
    }

    public Kind kind = Kind.CoinBurst;

    void Start()
    {
        Color gold = new Color(1f, 0.82f, 0.3f);
        Color violet = new Color(0.65f, 0.35f, 1f);
        switch (kind)
        {
            case Kind.MuzzleFlash:
                StarDriftVFX.Muzzle(transform.position, transform.forward);
                break;
            case Kind.ImpactSparks:
                StarDriftVFX.Impact(transform.position, transform.forward, false);
                break;
            case Kind.CoinBurst:
                StarDriftVFX.Pickup(transform.position, gold);
                break;
            case Kind.DeathBurst:
                StarDriftVFX.Death(transform.position, new Color(1f, 0.35f, 0.45f));
                break;
            case Kind.GravityRing:
                StarDriftVFX.GravityRing(transform.position, transform.up);
                break;
            case Kind.PortalMotes:
                StarDriftVFX.Follow(transform, violet, 0.06f, 8f);
                break;
            case Kind.SpaceDust:
                StarDriftVFX.Follow(transform, new Color(0.75f, 0.8f, 1f, 0.35f), 0.03f, 6f);
                break;
            case Kind.HealSparkles:
                StarDriftVFX.HealLink(transform.position, transform.position + Vector3.up);
                break;
            case Kind.LaunchTrail:
                StarDriftVFX.Follow(transform, gold, 0.1f, 24f);
                break;
        }
    }
}
