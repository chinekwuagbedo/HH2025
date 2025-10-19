using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    private HashSet<ItemData> collectedItems = new HashSet<ItemData>();

    private void Awake()
    {
        // Singleton pattern setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persists across scenes
        }
    }

    public void AddItem(ItemData item)
    {
        if (item != null)
        {
            collectedItems.Add(item);
            Debug.Log("Collected: " + item.itemName);
        }
    }

    public void RemoveItem(ItemData item)
    {
        if (item != null)
        {
            collectedItems.Remove(item);
            Debug.Log("Removed: " + item.itemName);
        }
    }

    public bool HasItem(ItemData item)
    {
        if (item == null) return false;
        return collectedItems.Contains(item);
    }
}