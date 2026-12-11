using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Full-screen gravity warp, low-health vignette, sprint stretch, and death fade.
/// Reads StarDrift shader globals, so gameplay only has to set those floats.
/// </summary>
public class GravityWarpFeature : ScriptableRendererFeature
{
    [SerializeField] Shader shader;
    [SerializeField] float warpStrength = 0.08f;
    [SerializeField] float vignette = 0.28f;

    Material material;
    WarpPass pass;

    public override void Create()
    {
        if (shader == null)
            shader = Shader.Find("StarDrift/GravityWarp");
        if (shader == null)
            return;

        if (material == null)
            material = CoreUtils.CreateEngineMaterial(shader);
        material.SetFloat("_WarpStrength", warpStrength);
        material.SetFloat("_Vignette", vignette);

        pass = new WarpPass(material)
        {
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing
        };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (material == null || pass == null)
            return;
        if (renderingData.cameraData.cameraType != CameraType.Game)
            return;
        if (!SaveGame.Data.postProcessing)
            return;
        pass.ConfigureInput(ScriptableRenderPassInput.Color);
        renderer.EnqueuePass(pass);
    }

    protected override void Dispose(bool disposing)
    {
        pass?.Dispose();
        CoreUtils.Destroy(material);
    }

    sealed class WarpPass : ScriptableRenderPass
    {
        readonly Material mat;
        RTHandle temp;

        public WarpPass(Material material)
        {
            mat = material;
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            var desc = renderingData.cameraData.cameraTargetDescriptor;
            desc.depthBufferBits = 0;
            desc.msaaSamples = 1;
            RenderingUtils.ReAllocateIfNeeded(ref temp, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_StarDriftWarp");
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (mat == null || temp == null)
                return;
            var source = renderingData.cameraData.renderer.cameraColorTargetHandle;
            if (source == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get("StarDrift Gravity Warp");
            Blitter.BlitCameraTexture(cmd, source, temp, mat, 0);
            Blitter.BlitCameraTexture(cmd, temp, source);
            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public void Dispose()
        {
            temp?.Release();
            temp = null;
        }
    }
}
