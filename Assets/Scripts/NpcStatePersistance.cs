using UnityEngine;
using UnityEngine.SceneManagement; // Required for managing scenes
using System.Collections.Generic;
using System.Linq;

public class NpcStatePersistence : MonoBehaviour
{
    // --- Singleton Pattern ---
    // This creates a single, static instance of this class that can be accessed from anywhere.
    public static NpcStatePersistence Instance { get; private set; }

    // This list is now private and will be populated automatically at runtime.
    private List<NPCDialogue> managedNpcsInCurrentScene = new List<NPCDialogue>();

    private const string NpcCompletedKeyPrefix = "NPC_Completed_";

    private void Awake()
    {
        // --- Enforce Singleton ---
        // If an instance already exists and it's not this one, destroy this one.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        // Otherwise, set this as the instance and make it persist across scenes.
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        // Subscribe to Unity's scene loaded event.
        // This makes our script react whenever a new scene is finished loading.
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent errors.
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// This method is called automatically by Unity every time a new scene is loaded.
    /// </summary>
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[Persistence] New scene '{scene.name}' loaded. Starting state management.");

        // First, create a safe copy of the list of NPCs from the PREVIOUS scene.
        List<NPCDialogue> npcsFromPreviousScene = new List<NPCDialogue>(managedNpcsInCurrentScene);

        // Now, save the state of the NPCs from the scene we just LEFT, using the safe copy.
        SaveNpcStates(npcsFromPreviousScene);

        // Then, find all the NPCs in the NEW scene we just entered.
        // This will clear and repopulate the main 'managedNpcsInCurrentScene' list.
        FindAllNpcsInScene();
        
        // Finally, load their saved states.
        LoadNpcStates();
    }
    
    void OnApplicationQuit()
    {
        Debug.Log("Application is quitting. Saving final NPC states for the current scene.");
        // Save the state of the NPCs that are currently active in the scene.
        SaveNpcStates(managedNpcsInCurrentScene);
    }

    private void FindAllNpcsInScene()
    {
        // We clear the old list and find all active NPCDialogue objects in the current scene.
        // The 'true' argument includes inactive objects, which is safer.
        managedNpcsInCurrentScene.Clear();
        managedNpcsInCurrentScene = FindObjectsOfType<NPCDialogue>(true).ToList();
        Debug.Log($"[Persistence] Found {managedNpcsInCurrentScene.Count} NPCs in scene '{SceneManager.GetActiveScene().name}'.");
    }

    private void LoadNpcStates()
    {
        if (managedNpcsInCurrentScene.Count == 0) return;

        Debug.Log("--- Loading NPC states for current scene ---");
        foreach (NPCDialogue npc in managedNpcsInCurrentScene)
        {
            if (npc == null) continue;

            string key = NpcCompletedKeyPrefix + npc.gameObject.name;
            int completedState = PlayerPrefs.GetInt(key, 0);

            Debug.Log($"Loading for '{npc.gameObject.name}': Found value {completedState}. Setting isCompleted = {(completedState == 1)}.");
            npc.isCompleted = (completedState == 1);
        }
        Debug.Log("--- NPC loading complete ---");
    }

    // This method now takes a specific list of NPCs to save.
    private void SaveNpcStates(List<NPCDialogue> npcsToSave)
    {
        if (npcsToSave == null || npcsToSave.Count == 0)
        {
            Debug.Log("[Persistence] No NPC states to save from previous scene.");
            return;
        }

        Debug.Log($"--- Saving NPC states for {npcsToSave.Count} NPCs ---");
        bool changesMade = false;
        foreach (NPCDialogue npc in npcsToSave)
        {
            // The NPC object from the previous scene might have already been destroyed.
            // A null check is the most important part to prevent errors.
            if (npc == null) 
            {
                Debug.LogWarning("[Persistence] Found a null NPC reference while trying to save. It was likely from the previous scene and already destroyed. Skipping.");
                continue; 
            }

            string key = NpcCompletedKeyPrefix + npc.gameObject.name;
            int completedState = npc.isCompleted ? 1 : 0;
            
            // Only write to PlayerPrefs if the value has actually changed.
            if(PlayerPrefs.GetInt(key, 0) != completedState)
            {
                Debug.Log($"Saving for '{npc.gameObject.name}': Storing value {completedState}.");
                PlayerPrefs.SetInt(key, completedState);
                changesMade = true;
            }
        }

        // Only save to disk if a change was actually made.
        if(changesMade)
        {
            PlayerPrefs.Save();
            Debug.Log("--- NPC states saved to disk ---");
        }
    }
}

