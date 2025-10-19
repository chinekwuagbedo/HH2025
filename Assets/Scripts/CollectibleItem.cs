using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Tooltip("The ScriptableObject defining this item.")]
    public ItemData itemData;

    private Transform mainCameraTransform;

    void Start()
    {
        // Find the main camera to face it
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        // Billboard effect: Always face the camera
        if (mainCameraTransform != null)
        {
            // Makes the object's forward vector point towards the camera
            transform.LookAt(transform.position + mainCameraTransform.rotation * Vector3.forward,
                mainCameraTransform.rotation * Vector3.up);
        }
    }
}