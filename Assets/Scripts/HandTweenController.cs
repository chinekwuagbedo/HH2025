using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HandTweenController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] RectTransform handTransform;
    [SerializeField] Image handImage;

    [Header("Tween Settings")]
    [SerializeField] float tweenDuration = 0.25f;
    [SerializeField] AnimationCurve tweenCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] KeyCode grabKey = KeyCode.G;
    [SerializeField] float holdTime = 0.3f; // how long to stay in grab pose

    [Header("Default Pose")]
    [SerializeField] Vector2 defaultPos = new Vector2(0, -200);
    [SerializeField] float defaultRotation = 0f;
    [SerializeField] Vector3 defaultScale = Vector3.one;
    [SerializeField] Sprite defaultSprite;

    [Header("Grab Pose")]
    [SerializeField] Vector2 grabPos = new Vector2(20, -180);
    [SerializeField] float grabRotation = -10f;
    [SerializeField] Vector3 grabScale = new Vector3(1.05f, 1.05f, 1);
    [SerializeField] Sprite grabSprite;

    Coroutine activeTween;
    bool isGrabbing = false;

    void Start()
    {
        if (handTransform == null)
            handTransform = GetComponent<RectTransform>();
        if (handImage == null)
            handImage = GetComponent<Image>();

        SetToDefaultInstant();
    }

    void Update()
    {
        HandleGrabInput();
    }

    void HandleGrabInput()
    {
        // Press G to grab
        if (Input.GetKeyDown(grabKey) && !isGrabbing)
        {
            StartCoroutine(GrabSequence());
        }
    }

    IEnumerator GrabSequence()
    {
        isGrabbing = true;
        yield return TweenPose(defaultPos, grabPos, defaultRotation, grabRotation, defaultScale, grabScale, grabSprite);
        yield return new WaitForSeconds(holdTime);
        yield return TweenPose(grabPos, defaultPos, grabRotation, defaultRotation, grabScale, defaultScale, defaultSprite);
        isGrabbing = false;
    }

    IEnumerator TweenPose(
        Vector2 startPos, Vector2 endPos,
        float startRot, float endRot,
        Vector3 startScale, Vector3 endScale,
        Sprite targetSprite)
    {
        float time = 0f;

        if (targetSprite != null)
            handImage.sprite = targetSprite;

        while (time < tweenDuration)
        {
            float t = tweenCurve.Evaluate(time / tweenDuration);
            handTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            handTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(startRot, endRot, t));
            handTransform.localScale = Vector3.Lerp(startScale, endScale, t);
            time += Time.deltaTime;
            yield return null;
        }

        // Snap final state
        handTransform.anchoredPosition = endPos;
        handTransform.localRotation = Quaternion.Euler(0, 0, endRot);
        handTransform.localScale = endScale;
    }

    public void SetToDefaultInstant()
    {
        handTransform.anchoredPosition = defaultPos;
        handTransform.localRotation = Quaternion.Euler(0, 0, defaultRotation);
        handTransform.localScale = defaultScale;
        handImage.sprite = defaultSprite;
    }
}
