using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraBlur : MonoBehaviour
{
    private Volume volume;
    private DepthOfField dof;
    private float targetFocusDistance;
    private float smoothVelocity;

    void Awake()
    {
        // find Volume on camera or in scene
        volume = GetComponent<Volume>();
        if (volume == null)
        {
            Debug.LogWarning("CameraBlur: No Volume found on camera!");
            return;
        }

        // get DepthOfField effect
        if (!volume.profile.TryGet(out dof))
        {
            Debug.LogWarning("CameraBlur: No DepthOfField found in Volume profile!");
        }
    }

    void Update()
    {
        if (dof != null)
        {
            // smooth blur transitions
            float current = dof.focusDistance.value;
            dof.focusDistance.value = Mathf.SmoothDamp(current, targetFocusDistance, ref smoothVelocity, 0.25f);
        }
    }

    public void EnableBlur()
    {
        if (dof != null)
        {
            targetFocusDistance = 0.1f; // very close focus -> background blur
        }
    }

    public void DisableBlur()
    {
        if (dof != null)
        {
            targetFocusDistance = 10f; // normal focus -> clear
        }
    }
}
