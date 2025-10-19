using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


/// <summary>
/// This component checks if all immediate child GameObjects are disabled.
/// If all children are disabled, it loads a specified scene.
/// </summary>
public class SceneSwitcher : MonoBehaviour
{
    [Tooltip("The name of the scene to load when all children are inactive. Make sure this scene is added to the Build Settings.")]
    public string sceneNameToLoad;

    // We check in the Update loop to continuously monitor the state of child objects.
    void Update()
    {
        // If a scene name hasn't been provided in the Inspector, do nothing.
        if (string.IsNullOrEmpty(sceneNameToLoad))
        {
            // Log an error once to remind the user to set the scene name.
            Debug.LogError("SceneNameToLoad is not set on the SceneSwitcher component on " + gameObject.name);
            // Disable this component to avoid spamming the console with errors.
            this.enabled = false; 
            return;
        }

        CheckChildrenStatus();
    }

    /// <summary>
    /// Checks the active status of all child objects and loads the scene if all are inactive.
    /// </summary>
    private void CheckChildrenStatus()
    {
        int childCount = transform.childCount;

        // If there are no children, there's nothing to check, so we exit.
        if (childCount == 0)
        {
            return;
        }

        int inactiveChildren = 0;

        // Loop through each child of this GameObject.
        foreach (Transform child in transform)
        {
            // Check if the child GameObject is inactive in the hierarchy.
            if (!child.gameObject.activeSelf)
            {
                inactiveChildren++;
            }
        }

        // If the number of inactive children equals the total number of children,
        // it means they are all disabled.
        if (inactiveChildren == childCount)
        {
            Debug.Log("All children are disabled. Switching to scene: " + sceneNameToLoad);
            // Start a coroutine that waits 7 seconds before loading the scene, then exit to avoid immediate load.
            StartCoroutine(DelayedLoad());
            return;

            IEnumerator DelayedLoad()
            {
                yield return new WaitForSeconds(7f);
                Debug.Log("Loading scene after 7 seconds: " + sceneNameToLoad);
                SceneManager.LoadScene(sceneNameToLoad);
            }


            SceneManager.LoadScene(sceneNameToLoad);
        }
    }
}
