using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class TitleSlotDropZone : MonoBehaviour, IDropHandler
{
    public DraggableItem currentTitle; // Note: Renamed to currentItem for reuse across slots
    public string acceptedItemID = ""; // <-- NEW: The ID this slot will accept
    public Action<DraggableItem> OnItemPlaced; // callback

    private void Update()
    {
        // Check if the item has been dragged out of the slot (parent change)
        if (currentTitle != null && currentTitle.transform.parent != transform)
        {
            currentTitle = null;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        DraggableItem dropped = eventData.pointerDrag.GetComponent<DraggableItem>();
        if (dropped == null) return; // Must have a DraggableItem component

        // 🛑 CRITICAL VALIDATION CHECK
        if (!string.IsNullOrEmpty(acceptedItemID) && dropped.itemID != acceptedItemID)
        {
            // Item rejected because the ID doesn't match what the slot accepts
            Debug.Log($"Drop Rejected: This slot is configured for '{acceptedItemID}', but received '{dropped.itemID}'.");
            return;
        }
        
        // --- Slot Occupancy Logic ---
        if (currentTitle != null && currentTitle != dropped)
        {
            // If the slot is occupied by a different item, move the old one back
            // Assumes dropped.parentAfterDrag was set before it was dragged
            currentTitle.transform.SetParent(currentTitle.parentAfterDrag);
            currentTitle.transform.localPosition = Vector3.zero;
        }

        // --- Placement Logic ---
        dropped.transform.SetParent(transform);
        dropped.transform.localPosition = Vector3.zero;
        dropped.parentAfterDrag = transform;

        currentTitle = dropped;

        // Notify manager immediately. This now only happens if the drop is valid.
        OnItemPlaced?.Invoke(dropped);
    }
}