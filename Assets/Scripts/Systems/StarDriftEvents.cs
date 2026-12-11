using System;
using UnityEngine;

public static class StarDriftEvents
{
    public static event Action<string> Speech;
    public static event Action EnemyHit;
    public static event Action CoinCollected;
    public static event Action GravityShifted;
    public static event Action<string> BossIntro;
    public static event Action<string> BossDefeated;
    public static event Action<float> PlayerDamaged;

    public static void Say(string line)
    {
        if (!string.IsNullOrEmpty(line))
            Speech?.Invoke(line);
    }

    public static void RaiseEnemyHit() => EnemyHit?.Invoke();
    public static void RaiseCoin() => CoinCollected?.Invoke();
    public static void RaiseGravity() => GravityShifted?.Invoke();
    public static void RaiseBossIntro(string name) => BossIntro?.Invoke(name);
    public static void RaiseBossDefeated(string name) => BossDefeated?.Invoke(name);
    public static void RaiseDamaged(Vector3 incomingDirection)
    {
        PlayerDamaged?.Invoke(incomingDirection.sqrMagnitude < 0.001f ? 0f : SignedAngle(incomingDirection));
    }

    static float SignedAngle(Vector3 worldDir)
    {
        Camera cam = Camera.main;
        if (cam == null)
            return 0f;
        Vector3 flat = Vector3.ProjectOnPlane(worldDir, cam.transform.forward);
        if (flat.sqrMagnitude < 0.0001f)
            return 0f;
        return Vector3.SignedAngle(-cam.transform.up, flat, cam.transform.forward);
    }
}
