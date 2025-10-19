using UnityEngine;
using UnityEngine.SceneManagement; // Required to load scenes

public class MainMenuController : MonoBehaviour
{
    // These functions can be linked to your buttons in the Inspector

    // Start Game
    public void StartGame()
    {
        // Replace "GameScene" with the exact name of your main game scene
        SceneManager.LoadScene("SampleScene");
    }

    // Go to About Page
    public void GoToAbout()
    {
        // Replace "AboutScene" with the exact name of your About scene
        SceneManager.LoadScene("AboutScene");
    }

    // Exit Game
    public void ExitGame()
    {
        Debug.Log("Game is exiting..."); // Only visible in the editor
        Application.Quit(); // Works in built versions, not the editor
    }
}
