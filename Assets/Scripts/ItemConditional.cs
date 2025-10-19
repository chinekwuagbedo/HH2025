using UnityEngine;

public class ItemConditional : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("The script will check if the player has this item in their inventory.")]
    [SerializeField] private ItemData itemToCheck;

    [Tooltip("The UI GameObject that will be hidden if the player has the item.")]
    [SerializeField] private GameObject uiObjectToToggle;

    void Update()
    {
        // Make sure both the item and UI object are assigned to prevent errors.
        if (itemToCheck == null || uiObjectToToggle == null)
        {
            // If something isn't set up, do nothing.
            return;
        }

        // Check the InventoryManager to see if the player has the specified item.
        if (InventoryManager.Instance.HasItem(itemToCheck))
        {
            // If the player HAS the item, make the UI image DISAPPEAR.
            uiObjectToToggle.SetActive(false);
        }
        else
        {
            // If the player does NOT have the item, make the UI image APPEAR.
            uiObjectToToggle.SetActive(true);
        }
    }
}