using UnityEngine;

public class ReturnObjective : MonoBehaviour
{
    public QuestManager questManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something entered: " + other.name);

        if (other.CompareTag("player"))
        {
            Debug.Log("Player reached return point!");

            questManager.ReturnToBoss();
        }
    }
}