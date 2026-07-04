using Unity.VisualScripting;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueManager dialogueManager;

    public QuestManager questManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player"))
        {
            dialogueManager.ShowDialogue("Collect 3 crystal for me!");

            questManager.StartQuest();
        }
    }
}
