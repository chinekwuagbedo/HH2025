using UnityEngine;
using TMPro; // Required for working with TextMeshPro components
using System.Collections;

/// <summary>
/// Manages a self-playing monologue that appears character by character using TextMeshPro.
/// Disables the GameObject it's attached to once the monologue is complete.
/// </summary>
public class MonologueManager : MonoBehaviour
{
    [Header("Monologue Content")]
    [Tooltip("The text to be displayed for the monologue.")]
    [TextArea(5, 10)] // Makes the string field larger in the Inspector for easier editing.
    public string monologueText;

    [Tooltip("The TextMeshPro UI component where the monologue will be displayed.")]
    public TMP_Text displayText;

    [Header("Typing Effect Settings")]
    [Tooltip("The delay between each character appearing, in seconds.")]
    public float typingSpeed = 0.05f;

    // This method is called when the script instance is being loaded.
    void Start()
    {
        // First, check if the TextMeshPro component has been assigned in the Inspector.
        if (displayText == null)
        {
            Debug.LogError("DisplayText is not assigned on the MonologueManager component on " + gameObject.name);
            // Disable this component to prevent further errors.
            this.enabled = false;
            return;
        }

        // Start the coroutine that will handle the typing effect.
        StartCoroutine(TypeMonologue());
    }

    /// <summary>
    /// A coroutine that displays the monologue text character by character.
    /// </summary>
    private IEnumerator TypeMonologue()
    {
        // Clear any existing text in the display area.
        displayText.text = "";

        // Loop through each character in the monologue string.
        foreach (char letter in monologueText.ToCharArray())
        {
            // Add the next letter to the display text.
            displayText.text += letter;
            // Wait for the specified amount of time before displaying the next letter.
            yield return new WaitForSeconds(typingSpeed);
        }

        // --- Optional Delay ---
        // You can add a delay here if you want the full text to remain on screen for a bit.
        // For example, to wait 2 seconds: yield return new WaitForSeconds(2);

        Debug.Log("Monologue finished. Disabling GameObject.");
        
        // Once the loop is complete, disable the entire GameObject this script is attached to.
        gameObject.SetActive(false);
    }
}

