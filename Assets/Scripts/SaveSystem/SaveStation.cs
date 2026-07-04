using UnityEngine;

public class SaveStation : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player"))
        {
            SaveManager.instance.SaveGame();

            Debug.Log("Game Saved at Save Station!");
        }
    }
}
