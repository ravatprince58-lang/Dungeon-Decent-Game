using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool isGameOver = false;
    public bool isGameWon = false;

    public GameObject gameOverUI;
    public GameObject gameWonUI;
    public GameObject gameSettingUI;

    public GameObject settingButton;
    public GameObject homeButton;

    public GameStateSound gameStateSound;
    public PlayerDeathSound playerDeathSound;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        //AudioManager.Instance.PlayGameplayMusic();

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
            gameWonUI.SetActive(false);
            gameSettingUI.SetActive(false);

            settingButton.SetActive(true);
        }
        else
        {
            Debug.Log("GameOverText is not Assign");
        }

        if(gameWonUI != null)
        {
            gameWonUI.SetActive(false);
        }
    }

    void OnEnable()
    {
        EventBus.OnDied += OnPLayerDied;
    }
    void OnDisable()
    {
        EventBus.OnDied -= OnPLayerDied;
        
    }

    public void GoToHome()
    {
        Debug.Log("GO TO HOME");
        SceneManager.LoadScene("MainMenuScene");
        Time.timeScale = 1f;
    }
    public void OpenSettingPanel()
    {
        Debug.Log("Open Setting Panel");
        gameSettingUI.SetActive(true);

        Time.timeScale = 0f;
    }
    public void CloseSettingPanel()
    {
        Debug.Log("Close Setting");
        gameSettingUI.SetActive(false);
        Time.timeScale = 1f;
    }
    public void ContinueGame()
    {
        Debug.Log("Continue Game");
        gameSettingUI.SetActive(false);
        Time.timeScale = 1f;
    }
    public void RestartGame()
    {
        Debug.Log("Restart Game");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }
    void Update()
    {
        if (isGameOver) return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if(enemies.Length == 0)
        {
            //isGameWon = true;

            OnPlayerSurvive();
        }
    }

    public void OnPLayerDied()
    {

        if (isGameOver) return;

        isGameOver = true;

        StartCoroutine(GameOverRoutine());

        Debug.Log("Game Is Over");

    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        gameOverUI.SetActive(true);

        gameOverUI.SetActive(true);

        yield return new WaitForSeconds(0.2f);

        Time.timeScale = 0f;
    }

    public void OnPlayerSurvive()
    {
        if (isGameWon) return;

        isGameWon = true;

        gameStateSound.PlayWin();

        gameWonUI.SetActive(true);

        Debug.Log("You Are Win The Game");

        Time.timeScale = 0f;
    }

    void OnDestory()
    {
        EventBus.OnDied -= OnPLayerDied; 
    }
}   