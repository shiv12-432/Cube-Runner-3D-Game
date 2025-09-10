using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public GameObject gameOverPannel;
    public GameObject winningPannel;
    public GameObject tapToStart;
    public GameObject scoreText;//here is mobile code
    public GameObject leftMovePannel;
    public GameObject rightMovePannel;
    
    
    
    // here is mobil code
    private void Start()
    {
        gameOverPannel.SetActive(false);
        tapToStart.SetActive(true);
        scoreText.SetActive(false);
        PauseGame();
        
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            StartGame();

        }
    }
    public void GameOver()
    {
        gameOverPannel.SetActive(true);
        scoreText.SetActive(false);
        leftMovePannel.SetActive(false);
        rightMovePannel.SetActive(false);
        
    }
   public void WinGame()
    {
        winningPannel.SetActive(true);
        scoreText.SetActive(false);
        leftMovePannel.SetActive(false);
        rightMovePannel.SetActive(false);

    }
    public void Restart()
    {
        
        SceneManager.LoadScene("Games");
    }
    public void QuitGame()
    {
        
        Application.Quit();
    }
    public void PauseGame()
    {
         
        Time.timeScale = 0f;
       
    }
    public void ResumeGame()
    {
       
        Time.timeScale = 1f;
       
    }
    public void StartGame()
    {
        scoreText.SetActive(true);
        tapToStart.SetActive(false);
        Time.timeScale = 1f;

    }
}
