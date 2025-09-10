using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class Score : MonoBehaviour
{
    public Text scoreTexts;
    public Text finalScoreText;
    public int myScore = 0;
     
    

    // Update is called once per frame
    void Update()
    {
        scoreTexts.text = myScore.ToString();
        finalScoreText.text ="Score : " + myScore.ToString();
    }
    public void AddScore(int score)
    {   
        myScore +=  score;
         
    }
}
