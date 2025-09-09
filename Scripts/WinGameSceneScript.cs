using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    public void RestartGame()
    {
        SceneManager.LoadScene("Level1");
        Debug.Log("restart btn clicked");
    }

    public void NextLevel()
    {
        SceneManager.LoadScene("Level2");
        Debug.Log("select level btn clicked");
    }
    public void MainMenuScene()
    {
        SceneManager.LoadScene("HomeScene");
        Debug.Log("home scene btn clicked");
    }

}
