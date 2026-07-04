using UnityEngine;

public class ItemUseManager : MonoBehaviour
{
    // References to the inventory system, player health, and player controller
    public InventorySystem inventory;
    public PlayerHealth playerHealth;
    public PlayerController playerController;
    public AmmoUI ammoSystem;

    //public void TestUseFirstItem()
    //{
    //    if (inventory.items.Count > 0)
    //    {
    //        UseItem(inventory.items[0]);
    //    }
    //}

    // This method is called when the player clicks the "Use" button for an item in the inventory UI
    public void UseItem(ItemData item)
    {
        // Handle item usage based on its type
        switch (item.itemType)
        {
            case ItemType.Medkit:
                Debug.Log("Player can Heal!");
                playerHealth.Heal(item.value);
                inventory.RemoveItem(item);
                break;

            case ItemType.SpeedBoost:
                StartCoroutine(SpeedBoost(item.value));
                inventory.RemoveItem(item);
                break;

            case ItemType.Shield:
                Debug.Log("Shield Activated!");
                inventory.RemoveItem(item);
                break;

            case ItemType.Ammo:
                Debug.Log("Ammo added!");
                ammoSystem.AddAmmo(item.value);
                inventory.RemoveItem(item);
                break;
        }
    }
    


    // This coroutine temporarily increases the player's speed for a duration of 5 seconds
    private System.Collections.IEnumerator SpeedBoost(int value)
    {
        float originalSpeed = playerController.speed;
        playerController.speed += value;

        // Wait for 5 seconds before reverting the speed back to its original value
        yield return new WaitForSeconds(5f);

        playerController.speed = originalSpeed;
    }
}