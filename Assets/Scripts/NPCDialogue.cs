using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    [Header("NPC Info")]
    public string characterName = "NPC";
    
    [Tooltip("Check this box if the player has already completed this NPC's task.")]
    public bool isCompleted = false;

    [Header("Dialogue Content")]
    [Tooltip("The dialogue to play before the task is completed.")]
    public List<DialogueLine> initialDialogueLines = new List<DialogueLine>();
    
    [Tooltip("The dialogue to play AFTER the task is completed.")]
    public List<DialogueLine> completedDialogueLines = new List<DialogueLine>();
}