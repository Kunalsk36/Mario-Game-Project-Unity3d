using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FirstPageScript : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("SelectLevel");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
