using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class Player_Movements : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float walkSpeed = 3f;
    [SerializeField] float sprintSpeed = 6f;
    [SerializeField] float jumpHeight = 1.2f;
    [SerializeField] float gravity = -9.81f;

    [Header("Mouse Look")]
    [SerializeField] Transform cameraTransform; // child camera
    [SerializeField, Range(0.1f, 10f)] float mouseSensitivity = 2f;
    float cameraPitch = 0f;

    [Header("Footsteps")]
    [SerializeField] AudioClip[] footstepClips;
    [SerializeField, Tooltip("Base seconds between steps at walk speed")] float baseStepInterval = 0.45f;
    [SerializeField, Range(0f, 0.5f)] float stepRandomness = 0.12f;
    [SerializeField, Range(0f, 0.5f), Tooltip("Chance to skip a step for slight discrepancy")] float skipStepChance = 0.08f;
    [SerializeField, Range(0f, 0.5f)] float pitchVariance = 0.08f;
    [SerializeField, Range(0f, 0.5f)] float volumeVariance = 0.08f;

    [Header("Camera Shake")]
    [SerializeField] bool enableFootstepShake = true;
    [SerializeField] float shakeMagnitude = 0.015f;
    [SerializeField] float shakeDuration = 0.1f;

    [SerializeField] public bool canLook = true;

    [SerializeField] PlayerHandController handController;

    CharacterController controller;
    AudioSource audioSource;

    Vector3 playerVelocity;
    float stepCycle = 0f;
    float nextStep = 0f;
    private Vector3 originalCameraPosition;
    private Coroutine cameraShakeCoroutine;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();

        if (cameraTransform == null && transform.childCount > 0)
            cameraTransform = transform.GetChild(0); // assume first child is camera
        
        if (cameraTransform != null)
        {
            originalCameraPosition = cameraTransform.localPosition;
        }

        // initialize next step
        nextStep = baseStepInterval;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();
        HandleFootsteps();
        if (controller.velocity.magnitude > 0.1f && controller.isGrounded)
        {
             if(handController != null) handController.ApplyBobbing(1f);
        }
    }

    void HandleMouseLook()
    {
       if (!canLook || cameraTransform == null) return;

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        cameraPitch -= mouseY * mouseSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -89f, 89f);

        cameraTransform.localEulerAngles = Vector3.right * cameraPitch;
        transform.Rotate(Vector3.up * (mouseX * mouseSensitivity));
    }

    void HandleMovement()
    {
        bool isGrounded = controller.isGrounded;
        if (isGrounded && playerVelocity.y < 0)
            playerVelocity.y = -1f; // keep grounded

        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");
        Vector3 input = new Vector3(inputX, 0f, inputZ);
        float inputMagnitude = Mathf.Clamp01(input.magnitude);

        bool isSprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        float targetSpeed = isSprinting ? sprintSpeed : walkSpeed;

        // move in local space
        Vector3 move = transform.TransformDirection(input.normalized) * targetSpeed * inputMagnitude;
        controller.Move(move * Time.deltaTime);

        // jump
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            playerVelocity.y = Mathf.Sqrt(2f * jumpHeight * -gravity);
        }

        // gravity
        playerVelocity.y += gravity * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    void HandleFootsteps()
    {
        if (footstepClips == null || footstepClips.Length == 0) return;

        // determine horizontal speed for step timing (ignore vertical velocity)
        Vector3 horizontalVel = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
        float speed = horizontalVel.magnitude;

        // when grounded and moving, advance step cycle
        if (controller.isGrounded && speed > 0.1f)
        {
            // faster speed -> shorter interval between steps
            float speedFactor = Mathf.Max(0.1f, speed / walkSpeed);
            float adjustedInterval = baseStepInterval / speedFactor;
            // advance by time
            stepCycle += Time.deltaTime;

            if (stepCycle >= nextStep)
            {
                // sometimes skip a step for slight discrepancy
                if (Random.value >= skipStepChance)
                {
                    PlayFootstep(adjustedInterval);
                }
                // schedule next
                float jitter = 1f + Random.Range(-stepRandomness, stepRandomness);
                nextStep = stepCycle + adjustedInterval * jitter;
            }
        }
        else if (!controller.isGrounded)
        {
            // while in air, don't accumulate steps; small buffer to avoid immediate step on landing
            stepCycle = 0f;
            nextStep = baseStepInterval;
        }
    }

    void PlayFootstep(float adjustedInterval)
    {
        if (footstepClips.Length == 0) return;

        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        float pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
        float volume = 0.6f + Random.Range(-volumeVariance, volumeVariance);

        audioSource.pitch = pitch; // set pitch for one-shot
        audioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        
        // Trigger camera shake
        if (enableFootstepShake && cameraTransform != null)
        {
            if (cameraShakeCoroutine != null)
            {
                StopCoroutine(cameraShakeCoroutine);
            }
            cameraShakeCoroutine = StartCoroutine(ShakeCamera());
        }
    }

    private IEnumerator ShakeCamera()
    {
        float elapsedTime = 0f;
        while (elapsedTime < shakeDuration)
        {
            // Calculate a random offset
            Vector3 randomPoint = originalCameraPosition + Random.insideUnitSphere * shakeMagnitude;
            // Apply the shake
            cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, randomPoint, Time.deltaTime * 10f); // Smooth the shake
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        // Reset camera position after shaking
        cameraTransform.localPosition = originalCameraPosition;
    }
}