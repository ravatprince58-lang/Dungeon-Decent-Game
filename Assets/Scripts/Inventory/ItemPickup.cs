using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData item;

    //  This method is called when another collider enters the trigger collider attached to the item pickup object.
    //  It checks if the other collider has an InventorySystem component, and if so, it adds the item to the inventory and destroys the pickup object.
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something touched me: " + other.name);

        GetComponent<MedkitSound>().PlayPickupSound();

        // Check if the other collider has an InventorySystem component
        InventorySystem inventory = other.GetComponent<InventorySystem>();

        // If the inventory is not null, it means the player has an inventory system,
        // so we can add the item to the inventory and destroy the pickup object.
        if (inventory != null)
        {
            Debug.Log("Picked up!");

            inventory.AddItem(item);

            Destroy(gameObject, 1f);
        }
    }
}