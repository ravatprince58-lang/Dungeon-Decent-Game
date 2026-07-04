using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public int slot = 5;

    // This list holds the items currently in the inventory.It is initialized as an empty list of ItemData objects.
    public List<ItemData> items = new List<ItemData>();

    // This delegate defines a method signature for an event that will be triggered whenever the inventory changes (e.g., when an item is added or removed).
    // The onInventoryChanged event can be subscribed to by other scripts (like InventoryUI) to update the UI whenever the inventory is modified.
    public delegate void OnInventoryChanged(); // - in short , this method is used to store fuctions.

    // The onInventoryChanged event is an instance of the OnInventoryChanged delegate, which can hold references to methods that match the delegate's signature. When the inventory changes, this event will be invoked, calling all subscribed methods.
    public OnInventoryChanged onInventoryChanged;

    // This method attempts to add an item to the inventory. It first checks if the inventory has reached its maximum capacity (defined by the slot variable).
    // If the inventory is full, it logs a message and returns false. If there is space, it adds the item to the items list, invokes the onInventoryChanged event to notify subscribers of the change, and returns true.
    public bool AddItem(ItemData item)
    {
        if(items.Count >= slot)
        {
            Debug.Log("Inventory is Full!");
            return false;
        }

        // If the inventory is not full, the item is added to the items list, and the onInventoryChanged event is invoked to notify any subscribers (like the UI) that the inventory has changed.
        items.Add(item);
        onInventoryChanged?.Invoke();
        return true;
    }

    // This method removes an item from the inventory. It checks if the item exists in the items list, and if it does, it removes the item and invokes the onInventoryChanged event to notify subscribers of the change.
    public void RemoveItem(ItemData item)
    {
        if (items.Contains(item))
        {
            items.Remove(item);
            onInventoryChanged?.Invoke();
        }
    }
}
