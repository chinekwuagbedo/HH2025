using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPop : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Pop Settings")]
    public float hoverScale = 1.1f;      // scale when hovered
    public float clickScale = 1.15f;     // scale when clicked
    public float animationSpeed = 8f;    // how fast it scales

    [Header("Click Sound")]
    public AudioClip clickClip;          // assign the click sound here

    private Vector3 originalScale;
    private bool isHovered = false;
    private bool isClicked = false;

    private void Start()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        // Determine target scale based on hover/click state
        Vector3 targetScale = originalScale;

        if (isClicked)
            targetScale = originalScale * clickScale;
        else if (isHovered)
            targetScale = originalScale * hoverScale;

        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * animationSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isClicked = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        isClicked = true;

        // Play sound via global AudioManager
        if (AudioManager.instance != null && clickClip != null)
        {
            AudioManager.instance.PlaySound(clickClip);
        }
        else
        {
            Debug.LogWarning("No AudioManager or click clip assigned on " + gameObject.name);
        }

        // Reset click pop after a short delay
        Invoke(nameof(ResetClick), 0.15f);
    }

    private void ResetClick()
    {
        isClicked = false;
    }
}
