using UnityEngine;
using UnityEngine.UI;

public class GameOverScorePanel : MonoBehaviour
{
    
    public Text gameOverScoreText;
    public Text gameOverCoinsText;
    void Start()
    {
        
        // Retrieve score and coins from PlayerPrefs
        int score = PlayerPrefs.GetInt("Score", 0);
        int coins = PlayerPrefs.GetInt("Coins", 0);

        // Display score and coins in the game over scene
       
            gameOverScoreText.text = "Score: " + score;
        

            gameOverCoinsText.text = "Coins: " + coins;
        
    }
}
