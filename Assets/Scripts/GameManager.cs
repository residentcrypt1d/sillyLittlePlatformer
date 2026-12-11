using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void RestartGame()
    {
        SceneManager.LoadScene("level1");
    }
    
    public void TitleScreen()
    {
        SceneManager.LoadScene("startGame");
    }
}