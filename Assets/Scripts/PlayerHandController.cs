using UnityEngine;
using UnityEngine.UI;

public class PlayerHandController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Camera playerCamera;
    [SerializeField] Image handImage;

    [Header("Sway Settings")]
    [SerializeField] float swayAmount = 15f;         // degrees or pixels of motion
    [SerializeField] float swaySmoothness = 6f;

    [Header("Bobbing Settings")]
    [SerializeField] float bobFrequency = 6f;
    [SerializeField] float bobAmplitude = 5f;

    [Header("Idle Tweening")]
    [SerializeField] float idleAmplitude = 2f;
    [SerializeField] float idleSpeed = 1f;

    Vector3 initialPos;
    Vector3 targetPos;
    Quaternion targetRot;

    float timeCounter = 0f;

    void Start()
    {
        if (handImage == null)
            handImage = GetComponentInChildren<Image>();

        if (playerCamera == null)
            playerCamera = Camera.main;

        initialPos = handImage.rectTransform.anchoredPosition;
    }

    void Update()
    {
        HandleLookSway();
        HandleIdleMotion();
    }

    void HandleLookSway()
    {
        // Capture mouse/camera delta
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Calculate target position offset (inverse to camera movement)
        float offsetX = -mouseX * swayAmount;
        float offsetY = -mouseY * swayAmount * 0.5f;

        // Smoothly lerp to new position
        Vector3 newPos = new Vector3(initialPos.x + offsetX, initialPos.y + offsetY, 0f);
        handImage.rectTransform.anchoredPosition = Vector3.Lerp(
            handImage.rectTransform.anchoredPosition,
            newPos,
            Time.deltaTime * swaySmoothness
        );
    }

    void HandleIdleMotion()
    {
        timeCounter += Time.deltaTime * idleSpeed;

        float idleX = Mathf.Sin(timeCounter) * idleAmplitude;
        float idleY = Mathf.Cos(timeCounter * 0.8f) * idleAmplitude;

        Vector3 offset = new Vector3(idleX, idleY, 0);
        handImage.rectTransform.anchoredPosition += new Vector2(idleX, idleY) * Time.deltaTime;
    }

    // Optional: call this during walking/running
    public void ApplyBobbing(float moveSpeed)
    {
        float bob = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude * moveSpeed;
        handImage.rectTransform.anchoredPosition = initialPos + new Vector3(0, bob, 0);
    }

    // Optional: Swap hand sprite for different actions
    public void SetHandSprite(Sprite newSprite)
    {
        if (handImage != null && newSprite != null)
            handImage.sprite = newSprite;
    }
}
