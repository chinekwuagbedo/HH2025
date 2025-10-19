using UnityEngine;
using UnityEngine.UI;
using System.Linq; // For cleaner Linq usage

public class FlyerGameManager : MonoBehaviour
{
    public static FlyerGameManager Instance;

    [Header("Slots")]
    public TitleSlotDropZone titleSlot;      // Slot for title
    public TitleSlotDropZone secondarySlot;  // Slot for secondary sprite
    public TitleSlotDropZone logoSlot;       // Slot for logo

    [Header("UI Elements")]
    public Button proceedButton;             // Proceed button after choosing title / logo
    public DraggableItem secondarySprite;    // The secondary sprite item
    public GameObject logo1;                 // Individual logo 1
    public GameObject logo2;                 // Individual logo 2
    public GameObject logo3;                 // Individual logo 3

    private bool titleLocked = false;
    private bool secondaryPlaced = false;
    private bool logoPlaced = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // --- Initialization and Hiding ---
        proceedButton.interactable = false;
        proceedButton.gameObject.SetActive(true); // ensure visible initially
        secondarySprite.gameObject.SetActive(false);
        logo1.SetActive(false);
        logo2.SetActive(false);
        logo3.SetActive(false);

        // Hook up Events
        titleSlot.OnItemPlaced += OnTitlePlaced;
        secondarySlot.OnItemPlaced += OnSecondaryPlaced;
        logoSlot.OnItemPlaced += OnLogoPlaced;
        proceedButton.onClick.AddListener(OnProceedClicked);

        // Lock secondary sprite initially
        if (secondarySprite != null) secondarySprite.isLocked = true;
    }

    // -------------------------------
    // Stage 1: Title Selection
    // -------------------------------
    private void OnTitlePlaced(DraggableItem chosenTitle)
    {
        if (titleLocked) return;

        // Enable proceed button
        proceedButton.interactable = true;

        // Remove unchosen titles
        foreach (DraggableItem title in FindObjectsOfType<DraggableItem>().Where(d => d.itemID == "Title" && d != chosenTitle))
        {
            Destroy(title.gameObject);
        }
    }

    private void OnProceedClicked()
    {
        // --- Stage 1: Lock title and show secondary sprite ---
        if (!titleLocked)
        {
            if (titleSlot.currentTitle == null) return;

            titleSlot.currentTitle.isLocked = true;
            titleLocked = true;

            // Hide button until secondary sprite placed
            proceedButton.interactable = false;

            // Show secondary sprite
            secondarySprite.gameObject.SetActive(true);
            secondarySprite.isLocked = false;
            return;
        }

        // --- Stage 3: Final proceed after logo placed (exit game) ---
        if (logoPlaced)
        {
            Debug.Log("Final Proceed Clicked! Exiting Game...");
            // TODO: Replace this with actual exit logic, scene change, etc.
            // For example: SceneManager.LoadScene("NextScene");
            proceedButton.gameObject.SetActive(false);
            return;
        }
    }

    // -------------------------------
    // Stage 2: Secondary Sprite
    // -------------------------------
    private void OnSecondaryPlaced(DraggableItem item)
    {
        if (secondaryPlaced) return;

        Debug.Log("Secondary Sprite Placed! Moving to Logo Stage.");

        secondaryPlaced = true;
        item.isLocked = true;

        // Enable logos
        logo1.SetActive(true); EnableDraggable(logo1);
        logo2.SetActive(true); EnableDraggable(logo2);
        logo3.SetActive(true); EnableDraggable(logo3);
    }

    private void EnableDraggable(GameObject logoGameObject)
    {
        if (logoGameObject == null) return;
        DraggableItem draggable = logoGameObject.GetComponent<DraggableItem>();
        if (draggable != null) draggable.isLocked = false;
    }

    // -------------------------------
    // Stage 3: Logo Selection
    // -------------------------------
    private void OnLogoPlaced(DraggableItem item)
    {
        if (logoPlaced) return;

        logoPlaced = true;
        item.isLocked = true;

        // Hide unchosen logos
        foreach (DraggableItem logo in FindObjectsOfType<DraggableItem>().Where(d => d.itemID == "Logo" && d != item))
        {
            Destroy(logo.gameObject);
        }

        // Show proceed button again for "exit game"
        proceedButton.interactable = true;
        proceedButton.gameObject.SetActive(true);

        // Remove old listeners just in case, then add scene-load listener
        proceedButton.onClick.RemoveAllListeners();
        proceedButton.onClick.AddListener(() =>
        {
            Debug.Log("Final Proceed Clicked! Loading 'SampleScene'...");
            UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
        });
    }
}

