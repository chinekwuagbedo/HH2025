using UnityEngine;
using UnityEngine.UI;

public class PixelCamera : MonoBehaviour
{
    [SerializeField] Camera playerCam;
    [SerializeField] RenderTexture pixelRenderTexture;
    [SerializeField] RawImage screenDisplay;

    void Start()
    {
        if (playerCam != null && pixelRenderTexture != null)
            playerCam.targetTexture = pixelRenderTexture;

        if (screenDisplay != null && pixelRenderTexture != null)
            screenDisplay.texture = pixelRenderTexture;
    }
}
