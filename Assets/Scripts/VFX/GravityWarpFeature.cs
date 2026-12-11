using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Full-screen gravity warp, low-health vignette, sprint stretch, and death fade.
/// Unity 6.3 only runs renderer features that record into the render graph.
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
        {
            pass = null;
            return;
        }

        if (material == null || material.shader != shader)
            material = CoreUtils.CreateEngineMaterial(shader);
        material.SetFloat("_WarpStrength", warpStrength);
        material.SetFloat("_Vignette", vignette);

        pass ??= new WarpPass();
        pass.material = material;
        pass.renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (pass == null || material == null || material.shader == null || !material.shader.isSupported)
            return;
        if (renderingData.cameraData.cameraType != CameraType.Game)
            return;
        if (!SaveGame.Data.postProcessing)
            return;
        renderer.EnqueuePass(pass);
    }

    protected override void Dispose(bool disposing)
    {
        CoreUtils.Destroy(material);
        material = null;
    }

    sealed class WarpPass : ScriptableRenderPass
    {
        public Material material;

        class PassData
        {
            public TextureHandle source;
            public Material material;
        }

        public WarpPass()
        {
            // Camera color has to be an intermediate texture. The backbuffer cannot be sampled.
            requiresIntermediateTexture = true;
        }

        static void ExecutePass(PassData data, RasterGraphContext context)
        {
            Blitter.BlitTexture(context.cmd, data.source, new Vector4(1f, 1f, 0f, 0f), data.material, 0);
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            if (material == null)
                return;

            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
            TextureHandle source = resourceData.activeColorTexture;
            if (!source.IsValid())
                return;

            TextureDesc desc = renderGraph.GetTextureDesc(source);
            desc.name = "_StarDriftWarp";
            desc.depthBufferBits = 0;
            desc.msaaSamples = MSAASamples.None;
            desc.clearBuffer = false;
            TextureHandle destination = renderGraph.CreateTexture(desc);

            using (var builder = renderGraph.AddRasterRenderPass<PassData>("StarDrift Gravity Warp", out var passData))
            {
                passData.source = source;
                passData.material = material;
                builder.UseTexture(passData.source, AccessFlags.Read);
                builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => ExecutePass(data, context));
            }

            resourceData.cameraColor = destination;
        }
    }
}
