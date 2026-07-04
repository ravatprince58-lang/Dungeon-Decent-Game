using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public QuestManager questManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Crystal Triggered! " + other.name);

        if (other.CompareTag("player"))
        {
            questManager.AddItem();

            Debug.Log("Item Collected!");

            Destroy(gameObject);
        }
    }
}