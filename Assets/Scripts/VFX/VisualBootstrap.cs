using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class VisualBootstrap : MonoBehaviour
{
    static Material skybox;
    static bool dustSpawned;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded += (_, __) => ApplyScene();
        ApplyScene();
        if (FindAnyObjectByType<VisualBootstrap>() == null)
        {
            var go = new GameObject("StarDrift Visuals");
            DontDestroyOnLoad(go);
            go.AddComponent<VisualBootstrap>();
        }
    }

    static void ApplyScene()
    {
        dustSpawned = false;
        ApplySkybox();
        ApplyCameras();
        ApplyPortals();
        new GameObject("Math Board Polish").AddComponent<MathBoardPolish>();
    }

    static void ApplySkybox()
    {
        Shader shader = Shader.Find("StarDrift/GravityShiftSkybox");
        if (shader == null || !shader.isSupported)
            return;
        if (skybox == null || skybox.shader != shader)
            skybox = new Material(shader);
        RenderSettings.skybox = skybox;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.14f, 0.26f);
    }

    static void ApplyCameras()
    {
        var cameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
        for (int i = 0; i < cameras.Length; i++)
        {
            var data = cameras[i].GetUniversalAdditionalCameraData();
            if (data == null)
                continue;
            data.renderPostProcessing = SaveGame.Data.postProcessing;
        }
    }

    static void ApplyPortals()
    {
        var renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null || renderer.sharedMaterial == null)
                continue;
            string mat = renderer.sharedMaterial.name;
            string obj = renderer.gameObject.name;
            if (mat.Contains("Portal") || obj.Contains("Portal") || obj.Contains("Nether"))
                StarDriftVFX.Follow(renderer.transform, new Color(0.7f, 0.35f, 1f, 0.8f), 0.05f, 5f);
        }
    }

    void LateUpdate()
    {
        var stats = Object.FindAnyObjectByType<PlayerStats>();
        float low = 0f;
        float dare = 0f;
        if (stats != null)
        {
            float ratio = stats.MaxHealth <= 0f ? 0f : stats.currentHealth / stats.MaxHealth;
            low = ratio <= 0f ? 0f : Mathf.InverseLerp(0.35f, 0.08f, ratio);
            dare = stats.MaxHealth <= 1.5f ? 1f : 0f;
        }
        Shader.SetGlobalFloat("_LowHealth", low);
        Shader.SetGlobalFloat("_DareDevil", dare);
        Shader.SetGlobalFloat("_DeathFade", PlayerStats.DeathFade);

        if (!dustSpawned)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                StarDriftVFX.Follow(player.transform, new Color(0.75f, 0.82f, 1f, 0.25f), 0.025f, 4f);
                dustSpawned = true;
            }
        }
    }
}

