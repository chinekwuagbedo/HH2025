using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PixelationRenderFeature : ScriptableRendererFeature
{
     class PixelationPass : ScriptableRenderPass
    {
        private Material pixelateMaterial;
        private RTHandle tempTexture;
        private int pixelWidth;
        private int pixelHeight;

        public PixelationPass(Material material)
        {
            pixelateMaterial = material;
            renderPassEvent = RenderPassEvent.AfterRenderingTransparents;
        }

        public void SetPixelSize(int width, int height)
        {
            pixelWidth = Mathf.Max(1, width);
            pixelHeight = Mathf.Max(1, height);
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            var desc = renderingData.cameraData.cameraTargetDescriptor;
            desc.width = pixelWidth;
            desc.height = pixelHeight;
            desc.depthBufferBits = 0;
            desc.msaaSamples = 1;

            RenderingUtils.ReAllocateIfNeeded(ref tempTexture, desc, FilterMode.Point, TextureWrapMode.Clamp, name: "_TempPixelTex");
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (pixelateMaterial == null)
                return;

            var cmd = CommandBufferPool.Get("PixelationPass");

            RTHandle cameraTarget = renderingData.cameraData.renderer.cameraColorTargetHandle;

            Blit(cmd, cameraTarget, tempTexture, pixelateMaterial);
            Blit(cmd, tempTexture, cameraTarget);

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public override void OnCameraCleanup(CommandBuffer cmd)
        {
            // RTHandle will be reused automatically
        }
    }

    [System.Serializable]
    public class Settings
    {
        public Material pixelateMaterial;
        [Range(32, 720)] public int pixelResolution = 144;
    }

    public Settings settings = new Settings();
    private PixelationPass pixelationPass;

    public override void Create()
    {
        pixelationPass = new PixelationPass(settings.pixelateMaterial);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (settings.pixelateMaterial == null)
            return;

        int width = settings.pixelResolution;
        int height = Mathf.RoundToInt(width / (Screen.width / (float)Screen.height));

        pixelationPass.SetPixelSize(width, height);
        renderer.EnqueuePass(pixelationPass);
    }
}