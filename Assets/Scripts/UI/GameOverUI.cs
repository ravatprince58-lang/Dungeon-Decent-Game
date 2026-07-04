using System.Threading;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    public GameObject gameOverPanel;

    private void OnEnable()
    {
        EventBus.OnPlayerDied += ShowGameOver;
    }

    private void OnDisable()
    {
        EventBus.OnPlayerDied -= ShowGameOver;
    }

    void ShowGameOver()
    {
        Debug.Log("GAME OVER EVENT RECEIVED");
        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}
