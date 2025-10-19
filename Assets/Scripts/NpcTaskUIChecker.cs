using UnityEngine;

public class NpcTaskUIChecker : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("The specific NPC this UI element should monitor.")]
    [SerializeField] private NPCDialogue targetNpc;

    [Tooltip("The UI GameObject that should be disabled when the task is complete.")]
    [SerializeField] private GameObject uiObjectToDisable;

    [Header("NPC Visuals")]
    [Tooltip("The SpriteRenderer component on the NPC you want to change.")]
    [SerializeField] private SpriteRenderer npcSpriteRenderer;

    [Tooltip("The new sprite to apply to the NPC after their task is completed.")]
    [SerializeField] private Sprite completedSprite;

    // A flag to prevent the script from running every frame after changes are applied.
    private bool hasAppliedChanges = false;

    void Start()
    {
        // On start, if the NPC is already completed, apply changes immediately.
        if (targetNpc != null && targetNpc.isCompleted)
        {
            ApplyCompletionChanges();
        }
    }

    void Update()
    {
        // Stop checking if changes have already been applied or if references are missing.
        if (hasAppliedChanges || targetNpc == null)
        {
            return;
        }

        // Check the boolean on the target NPC.
        if (targetNpc.isCompleted)
        {
            ApplyCompletionChanges();
        }
    }

    private void ApplyCompletionChanges()
    {
        // If the task is complete, disable the UI object.
        if (uiObjectToDisable != null)
        {
            uiObjectToDisable.SetActive(false);
        }

        // Change the NPC's sprite if both the renderer and new sprite are assigned.
        if (npcSpriteRenderer != null && completedSprite != null)
        {
            npcSpriteRenderer.sprite = completedSprite;
        }

        // Set our flag so this logic only runs once.
        hasAppliedChanges = true;
    }
}