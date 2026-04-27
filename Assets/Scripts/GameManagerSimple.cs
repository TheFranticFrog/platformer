using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerSimple : MonoBehaviour
{


    //define ui elem
    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI messageText;

    //define gbvars
    private int score = 0;
    private bool gameOver = false;




    //create instance of an object and point it at itself
    public static GameManagerSimple Instance;

    //simple singleton loop using void awake
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }



    



    //start
    void Start()
    {
        UpdateScoreUI();
        ShowMessage(""); //empty at start
    }

    //update once a frame
    void Update()
    {
        //handle win, lose, and restart
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }




    //score void
    public void AddScore(int amount)
    {
        if (gameOver) return;
        score += amount;
        
        UpdateScoreUI();
    }

    //display msg void
    public void ShowMessage(string msg)
    {
        if (messageText.text != null) messageText.text = msg;

    }

    //win void
    public void Win()
    {
        gameOver = true;
        ShowMessage("vicotory!!!!! the R in Restart stands for Restart.");

        //stop when win
        Time.timeScale = 0f;
    }

    //void loseeee
    public void Lose()
    {
        gameOver = true;
        ShowMessage("Loss. the R in Restart stands for Restart.");

        //stop when loss
        Time.timeScale = 0f;
    }

    //void to updui
    private void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

}






