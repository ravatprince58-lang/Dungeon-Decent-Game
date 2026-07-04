using System.Data.Common;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public GameObject SettingPanel;
    public GameObject BlurBackaground;

    void Start()
    {
        if (SettingPanel != null)
        {
            SettingPanel.SetActive(false);
            BlurBackaground.SetActive(false);
        }
        else
        {
            Debug.Log("SettingPanel is not Assign");
        }
    }
    public void ExitGame()
    {
        Application.Quit();

        Debug.Log("Exit");
    }
    public  void PlayaGame()
    {
        Invoke("LoadGameScene", 0.08f);
    }
    public void LoadGameScene()
    {
        // Load the game scene
        SceneManager.LoadScene("GameScene");
    }
    public void OpenSettingPanel()
    {
        Debug.Log("Open Setting");
        SettingPanel.SetActive(true);
        BlurBackaground.SetActive(true);
    }

    void ClosePanel()
    {
        Invoke("ClosePanel", 0.8f);
    }
    public void CloseSettingPanel()
    {
        Debug.Log("Close home Setting");
        SettingPanel.SetActive(false);
        BlurBackaground.SetActive(false);
    }


}
