using UnityEngine;

public class GlobalPixelizer : MonoBehaviour
{
    public Material pixelMaterial;

    void Start()
    {
        foreach (var rend in FindObjectsOfType<Renderer>())
        {
            rend.material = pixelMaterial;
        }
    }
}