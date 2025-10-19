using UnityEngine;

public class doit : MonoBehaviour
{
    [SerializeField] private float minDistance = 2f; // Minimum distance before rotation stops

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Check distance to camera
        float distanceToCamera = Vector3.Distance(transform.position, Camera.main.transform.position);
        
        // Only rotate if we're far enough away
        if (distanceToCamera > minDistance)
        transform.LookAt(Camera.main.transform);

        
    }
}
