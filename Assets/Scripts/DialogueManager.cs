using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

using System.Collections.Generic;
using UnityEngine;

// It's good practice to have these in their own file or at least outside
// the main MonoBehaviour class so they can be referenced by other scripts.

[System.Serializable]
public class DialogueChoice
{
    [TextArea(1, 3)]
    public string choiceText;
    public int nextLineIndex;
    
    [Header("Conditions & Actions")]
    [Tooltip("If set, this choice will only appear if the player has this item.")]
    public ItemData requiredItem;
    
    [Tooltip("If set, this item will be removed from inventory when choice is selected.")]
    public ItemData itemToConsume;

    [Tooltip("Check this if selecting this choice completes the NPC's task.")]
    public bool marksTaskAsCompleted; // <-- NEW FIELD
}
[System.Serializable]
public class DialogueLine
{
    public string speakerName; // <-- NEW: Who is speaking this line?
    [TextArea(2, 5)]
    public string lineText;
    public List<DialogueChoice> choices = new List<DialogueChoice>();
}
public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameTextComponent;
    public TextMeshProUGUI lineTextComponent;
    public GameObject choiceButtonPrefab;
    public Transform choiceContainer;

    [Header("Settings")]
    public float textSpeed = 0.03f;

    // Private state variables
    private List<DialogueLine> currentLines;
    private int index;
    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private bool dialogueActive = false;
    private NPCDialogue currentNPC;

    // References to other systems
    private Player_Movements playerMovement;
    private CameraBlur cameraBlur;

    void Awake()
    {
        playerMovement = FindObjectOfType<Player_Movements>();
        cameraBlur = FindObjectOfType<CameraBlur>();
        dialoguePanel.SetActive(false);
    }

    public void StartDialogue(NPCDialogue npcDialogue)
    {
        currentNPC = npcDialogue;
        dialogueActive = true;
        dialoguePanel.SetActive(true);

        // Logic to choose which dialogue list to use
        if (currentNPC.isCompleted)
        {
            currentLines = currentNPC.completedDialogueLines;
        }
        else
        {
            currentLines = currentNPC.initialDialogueLines;
        }

        // If there's nothing to say, just end immediately
        if (currentLines == null || currentLines.Count == 0)
        {
            EndDialogue();
            return;
        }

        index = 0;

        // Lock player, blur camera, etc.
        if (playerMovement != null) playerMovement.canLook = false;
        if (cameraBlur != null) cameraBlur.EnableBlur();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        DisplayLine();
    }

    void Update()
    {
        if (!dialogueActive) return;

        // Skip typing or advance dialogue on click
        if (Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                StopCoroutine(typingCoroutine);
                lineTextComponent.text = currentLines[index].lineText;
                isTyping = false;
                if (currentLines[index].choices.Count > 0)
                    ShowChoices();
            }
            else if (currentLines[index].choices.Count == 0)
            {
                NextLine();
            }
        }
    }

    void DisplayLine()
    {
        foreach (Transform child in choiceContainer)
            Destroy(child.gameObject);

        // Set the speaker's name
        string speaker = currentLines[index].speakerName;
        if (!string.IsNullOrEmpty(speaker))
        {
            nameTextComponent.text = speaker;
        }
        else if(currentNPC != null)
        {
            nameTextComponent.text = currentNPC.characterName;
        } else {
            nameTextComponent.text = "???";
        }

        // Start typing the line
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeLine(currentLines[index].lineText));
    }

    IEnumerator TypeLine(string line)
    {
        isTyping = true;
        lineTextComponent.text = string.Empty;
        foreach (char c in line)
        {
            lineTextComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
        isTyping = false;

        if (currentLines[index].choices.Count > 0)
            ShowChoices();
    }

    void ShowChoices()
    {
        foreach (Transform child in choiceContainer)
            Destroy(child.gameObject);

        foreach (DialogueChoice choice in currentLines[index].choices)
        {
            if (choice.requiredItem == null || InventoryManager.Instance.HasItem(choice.requiredItem))
            {
                GameObject btn = Instantiate(choiceButtonPrefab, choiceContainer);
                btn.GetComponentInChildren<TextMeshProUGUI>().text = choice.choiceText;
                btn.GetComponent<Button>().onClick.AddListener(() => OnChoiceSelected(choice));
                btn.SetActive(true);
            }
        }
    }

    // This is the single, correct version of the method.
    void OnChoiceSelected(DialogueChoice choice)
    {
        if (choice.itemToConsume != null)
        {
            InventoryManager.Instance.RemoveItem(choice.itemToConsume);
        }
        
        if (choice.marksTaskAsCompleted && currentNPC != null)
        {
            currentNPC.isCompleted = true;
            Debug.Log($"Task for {currentNPC.characterName} marked as complete.");
        }

        if (choice.nextLineIndex >= 0 && choice.nextLineIndex < currentLines.Count)
        {
            index = choice.nextLineIndex;
            DisplayLine();
        }
        else
        {
            EndDialogue();
        }
    }

    void NextLine()
    {
        if (index < currentLines.Count - 1)
        {
            index++;
            DisplayLine();
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        dialogueActive = false;
        if(dialoguePanel != null) dialoguePanel.SetActive(false);

        if (playerMovement != null) playerMovement.canLook = true;
        if (cameraBlur != null) cameraBlur.DisableBlur();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentNPC = null;
    }

    public bool IsDialogueActive()
    {
        return dialogueActive;
    }
}