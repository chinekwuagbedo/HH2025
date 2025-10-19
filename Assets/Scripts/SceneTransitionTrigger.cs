using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionTrigger : MonoBehaviour
{
    [SerializeField] private string targetScene; // The scene to load
    [SerializeField] private float returnDelay = 20f; // How long to stay before returning
    private string originalScene;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Ensure the collider belongs to the player
        {
            originalScene = SceneManager.GetActiveScene().name;
            PlayerPrefs.SetString("OriginalScene", originalScene); // Store original scene name
            PlayerPrefs.SetFloat("ReturnDelay", returnDelay); // Store delay time
            PlayerPrefs.Save();
            
            Cursor.visible = true;
            SceneManager.LoadScene(targetScene);
        }
    }
}
