using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public PlayerScript playerScript;
    public Score score;
    public GameController gameController;
    public AudioSource audioSource;
    public AudioSource audioSource1;
    public AudioSource audioSource12;
    public AudioSource BackGroundMusic;

    private void OnTriggerEnter(Collider otherObj)
    {
        if (otherObj.gameObject.tag == "Collectables")
        {
            audioSource.Play();
            score.AddScore(1);
            Destroy(otherObj.gameObject);
        }
         
    }
    private void OnCollisionEnter(Collision OtherObj)
    {
        if (OtherObj.gameObject.tag == "Obstackles")
        {
            audioSource1.Play();
            BackGroundMusic.Stop();
            gameController.GameOver();
            playerScript.enabled = false;
           
        }
        if (OtherObj.gameObject.tag == "Finish")
        {
            audioSource12.Play();
            BackGroundMusic.Stop();
            playerScript.enabled = false;
            gameController.WinGame(); 
        }
    }
}
