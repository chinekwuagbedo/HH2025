using UnityEngine;
using UnityEngine.UI;

public class PixelCameraSetup : MonoBehaviour
{
    [SerializeField] RenderTexture pixelRenderTexture;
    [SerializeField] RawImage screenDisplay;

    void Start()
    {
        if (pixelRenderTexture == null || screenDisplay == null)
        {
            Debug.LogError("PixelCameraSetup: Assign both RenderTexture and RawImage in Inspector.");
            return;
        }

        // Make sure the camera renders into the texture
        GetComponent<Camera>().targetTexture = pixelRenderTexture;

        // Make sure the RawImage displays it
        screenDisplay.texture = pixelRenderTexture;
    }
}
