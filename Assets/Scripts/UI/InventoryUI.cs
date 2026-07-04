using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public InventorySystem inventory;
    public Transform slotParent;
    public GameObject slotPrefab;

    void Start()
    {
        // Debugging logs to check if references are set correctly
        Debug.Log("Inventory = " + inventory);
        Debug.Log("SlotPerent = " + slotParent);
        Debug.Log("SlotPrefabs = " + slotPrefab);

        // Check if inventory is assigned and subscribe to the event
        if (inventory != null)
        {
            // Subscribe to the inventory change event
            inventory.onInventoryChanged += UpdateUI;
        }
        UpdateUI();
    }

   
    public void UpdateUI()
    {
        // Debugging logs to check if references are set correctly before updating UI
        if (slotParent == null)
        {
            Debug.LogError("SlotParent Missing!");
            return;
        }

        if (slotPrefab == null)
        {
            Debug.LogError("SlotPrefab Missing!");
            return;
        }

        // Clear existing slots
        foreach (Transform child in slotParent)
        {
            Destroy(child.gameObject);
        }

        // Create new slots based on the inventory items
        foreach (ItemData item in inventory.items)
        {
            Debug.Log("Creating slot");

            // Instantiate a new slot and set its parent
            GameObject slot = Instantiate(slotPrefab, slotParent);

            Button btn = slot.GetComponent<Button>();

            if (btn != null)
            {
                btn.onClick.AddListener(() => FindObjectOfType<ItemUseManager>().UseItem(item));
            }

            // Get the Image component from the slot and set the sprite to the item's icon
            Image img = slot.transform.Find("Icon").GetComponent<Image>();

            Debug.Log("Image = " + img);

            // Check if the Image component and item are not null before setting the sprite
            if (img != null && item != null)
            {
                img.sprite = item.icon;
                Debug.Log("Item = " + item.itemName + " | Type = " + item.itemType + " | Icon = " + item.icon.name);
                img.enabled = true;
            }
        }
    }
}