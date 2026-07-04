using UnityEngine;
using TMPro;
public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel;

    public TextMeshProUGUI dialogueText;

    public void ShowDialogue(string massage)
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = massage;
    }

    public void CloseDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}
