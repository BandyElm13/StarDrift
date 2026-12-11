using UnityEngine;

public static class CameraFeel
{
    public static float Shake;
    public static float Recoil;
    public static float FovKick;
    public static float Roll;

    public static void AddShake(float amount)
    {
        if (!SaveGame.Data.screenShake)
            return;
        Shake = Mathf.Max(Shake, amount);
    }

    public static void AddRecoil(float pitch)
    {
        Recoil += pitch;
    }

    public static void AddFov(float kick)
    {
        FovKick = Mathf.Max(FovKick, kick);
    }

    public static void Decay()
    {
        float dt = Time.deltaTime;
        Shake = Mathf.MoveTowards(Shake, 0f, dt * 8f);
        Recoil = Mathf.Lerp(Recoil, 0f, dt * 10f);
        FovKick = Mathf.MoveTowards(FovKick, 0f, dt * 40f);
        Roll = Mathf.Lerp(Roll, 0f, dt * 8f);
    }
}
