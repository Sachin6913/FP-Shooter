using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] TMP_Text enemiesLeftText;
    [SerializeField] GameObject youWinText;
    int enemiesLeft = 0;
    const string ENEMIES_LEFT_STRING = "Enemies Left : ";
    public void AdjustEnemiesLeft(int amount)
    {
        enemiesLeft += amount;
        enemiesLeftText.text = ENEMIES_LEFT_STRING + enemiesLeft.ToString();

       if (enemiesLeft <= 0 && SceneManager.GetActiveScene().buildIndex == 1)
       {
           youWinText.SetActive(true);
           Invoke(nameof(LoadNextScene), 2f);
       }
       else if(enemiesLeft <= 0)
       {
          youWinText.SetActive(true);
       }          
    }
    void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
}

    public void RestartLevelButton()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
    public void QuitButton()
    {
        Debug.LogWarning("Does not work in the Unity Editor!");
        Application.Quit();
    }
    public void startgame()
    {
        SceneManager.LoadScene(1);
    }
}   
