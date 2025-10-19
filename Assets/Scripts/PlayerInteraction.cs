using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("UI & Managers")]
    [Tooltip("The 'Press E to talk' UI element")]
    [SerializeField] private GameObject interactPrompt;
    [Tooltip("The Dialogue Manager that will display the conversation")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private TextMeshProUGUI promptText;

    [Header("Interaction Settings")]
    [Tooltip("The tag assigned to all NPC GameObjects")]
    [SerializeField] private string npcTag = "NPC";

    [SerializeField] private string collectibleTag = "Collectible";

    // Private state variables
    private bool isNearNPC = false;
    private bool isNearCollectible = false;
    private NPCDialogue currentNpcDialogue; // Stores the dialogue component of the nearby NPC

    private CollectibleItem currentCollectible;

    void Start()
    {
        // Ensure UI is hidden at the start
        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void Update()
    {
        // Check for interaction input only if the player is near an NPC
        // and the dialogue UI is not already active.
        if (isNearNPC && Keyboard.current.eKey.wasPressedThisFrame && !dialogueManager.IsDialogueActive())
        {
            // We have a valid NPC, so start the dialogue
            if (currentNpcDialogue != null)
            {
                dialogueManager.StartDialogue(currentNpcDialogue);
                // Hide the "Press E" prompt once dialogue begins
                interactPrompt.SetActive(false);
            }
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (isNearCollectible)
            {
                if (currentCollectible != null)
                {
                    // Add to inventory and destroy the object
                    InventoryManager.Instance.AddItem(currentCollectible.itemData);
                    Destroy(currentCollectible.gameObject);

                    // Clear state and hide prompt
                    isNearCollectible = false;
                    currentCollectible = null;
                    interactPrompt.SetActive(false);
                }

                else return;
            }
        }
    }

    // Called when the player enters the NPC's trigger collider
    void OnTriggerEnter(Collider other)
    {

        UpdatePromptText("Press E to Talk");
        // Check if the object has the correct tag
        if (other.CompareTag(npcTag))
        {
            // Try to get the NPCDialogue component from the object
            currentNpcDialogue = other.GetComponent<NPCDialogue>();

            // If the component exists, we are near a valid NPC
            if (currentNpcDialogue != null)
            {
                isNearNPC = true;
                if (interactPrompt != null)
                {
                    
                    interactPrompt.SetActive(true);
                }
            }
        }

        else if (other.CompareTag(collectibleTag))
        {
            currentCollectible = other.GetComponent<CollectibleItem>();
            if (currentCollectible != null)
            {
                isNearCollectible = true;
                UpdatePromptText("Press F to Grab " + currentCollectible.itemData.itemName);
                interactPrompt.SetActive(true);
            }
        }
    }

    // Called when the player exits the NPC's trigger collider
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(npcTag))
        {
            isNearNPC = false;
            currentNpcDialogue = null;
        }
        else if (other.CompareTag(collectibleTag))
        {
            isNearCollectible = false;
            currentCollectible = null;
        }

        // Hide prompt only if not near any interactable object
        if (!isNearNPC && !isNearCollectible)
        {
            interactPrompt.SetActive(false);
        }
    }

    private void UpdatePromptText(string text)
    {
        if (promptText != null)
        {
            promptText.text = $"{text}";
        }
    }
}