using UnityEngine;
using UnityEngine.SceneManagement; // Required to load scenes

public class BackButton : MonoBehaviour
{
    // These functions can be linked to your buttons in the Inspector

    // Start Game
    public void GoBack()
    {
        // Replace "GameScene" with the exact name of your main game scene
        SceneManager.LoadScene("Intro");
    }

}
