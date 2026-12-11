using UnityEngine;

public static class StarDriftVFX
{
    static Material particleMat;

    public static void Burst(Vector3 position, Vector3 direction, Color color, int count, float speed, float size, float life, bool loop = false)
    {
        var go = new GameObject("sd-vfx");
        go.transform.position = position;
        if (direction.sqrMagnitude > 0.001f)
            go.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.playOnAwake = false;
        main.duration = life;
        main.loop = loop;
        main.startLifetime = life;
        main.startSpeed = speed;
        main.startSize = size;
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = Mathf.Max(count, 8);
        main.gravityModifier = 0f;

        var emission = ps.emission;
        emission.rateOverTime = loop ? count : 0f;
        if (!loop)
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.Clamp(count, 1, 80)) });

        var shape = ps.shape;
        shape.shapeType = loop ? ParticleSystemShapeType.Sphere : ParticleSystemShapeType.Cone;
        shape.radius = loop ? 1.4f : 0.05f;
        shape.angle = loop ? 0f : 22f;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = ParticleMaterial();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        ps.Play();
        if (!loop)
            Object.Destroy(go, life + 0.4f);
    }

    public static ParticleSystem Follow(Transform target, Color color, float size, float rate)
    {
        var go = new GameObject("sd-follow");
        go.transform.SetParent(target, false);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = 0.8f;
        main.startSpeed = 0.15f;
        main.startSize = size;
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 64;
        var emission = ps.emission;
        emission.rateOverTime = rate;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.6f;
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = ParticleMaterial();
        ps.Play();
        return ps;
    }

    public static void Muzzle(Vector3 position, Vector3 forward)
    {
        Burst(position, forward, new Color(1f, 0.85f, 0.4f), 10, 7f, 0.08f, 0.08f);
    }

    public static void Impact(Vector3 position, Vector3 normal, bool enemy)
    {
        Color color = enemy ? new Color(1f, 0.45f, 0.7f) : new Color(0.7f, 0.85f, 1f);
        Burst(position, normal, color, 14, 4.5f, 0.06f, 0.25f);
    }

    public static void Pickup(Vector3 position, Color color)
    {
        Burst(position, Vector3.up, color, 22, 3.2f, 0.09f, 0.45f);
    }

    public static void Death(Vector3 position, Color color)
    {
        Burst(position, Vector3.up, color, 28, 4f, 0.12f, 0.6f);
    }

    public static void GravityRing(Vector3 position, Vector3 up)
    {
        var go = new GameObject("sd-ring");
        go.transform.position = position;
        go.transform.rotation = Quaternion.LookRotation(Vector3.Cross(up, Vector3.right).sqrMagnitude > 0.01f ? Vector3.Cross(up, Vector3.right) : Vector3.forward, up);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.startLifetime = 0.45f;
        main.startSpeed = 6f;
        main.startSize = 0.12f;
        main.startColor = new Color(0.65f, 0.4f, 1f, 0.9f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 48;
        var emission = ps.emission;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 36) });
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.4f;
        shape.radiusThickness = 0f;
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = ParticleMaterial();
        ps.Play();
        Object.Destroy(go, 1.2f);
    }

    public static void HealLink(Vector3 from, Vector3 to)
    {
        Burst(from, (to - from).normalized, new Color(0.55f, 1f, 0.85f), 12, 2f, 0.08f, 0.4f);
        Burst(to, Vector3.up, new Color(0.7f, 1f, 0.9f), 10, 1.5f, 0.1f, 0.4f);
    }

    static Material ParticleMaterial()
    {
        if (particleMat != null)
            return particleMat;
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");
        particleMat = new Material(shader);
        particleMat.SetColor("_BaseColor", Color.white);
        return particleMat;
    }
}
