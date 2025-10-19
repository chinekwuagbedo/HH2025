using UnityEngine;

public class DisplayPixelRender : MonoBehaviour
{
    public RenderTexture pixelTexture;

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (pixelTexture != null)
            Graphics.Blit(pixelTexture, dest);
        else
            Graphics.Blit(src, dest);
    }
}
