using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void RestartGame()
    {
        SceneManager.LoadScene("platformer");
    }
    
    public void TitleScreen()
    {
        SceneManager.LoadScene("startGame");
    }
}