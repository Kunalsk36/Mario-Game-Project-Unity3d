using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameOverSceneScript : MonoBehaviour
{
    public void RestartGame()
    {
        SceneManager.LoadScene("Level1");
        Debug.Log("restart btn clicked");
    }

    public void selectLevel()
    {
        SceneManager.LoadScene("SelectLevel");
        Debug.Log("select level btn clicked");
    }
    public void ExitGame()
    {
        Application.Quit();
    }

}
