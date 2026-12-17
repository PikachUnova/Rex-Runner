using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class RunnerGame : MonoBehaviour
{
    public static RunnerGame runnerGame;

    public int score = 0;
    public TMP_Text scoreText;
    private float scoreTime;
    private float scoreInterval = 0.1f;


    public int highScore;
    public TMP_Text highScoreText;

    public TMP_Text highScoreResultText;
    public TMP_Text newRecordText;
    

    public bool isGameOver = true;

    public GameObject gameOverScreen;
    public GameObject scoreScreen;
    public GameObject startScreen;

    void Awake()
    {
        if (runnerGame != null && runnerGame != this)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(this);
        runnerGame = this;

        highScore = PlayerPrefs.GetInt("HighestScore", 0);
        scoreText.text = "Score: " + score;
        highScoreText.text = "High Score: " + highScore;
        startScreen.SetActive(true);
        Time.timeScale = 0.0f;
    }

    //check if the game has started
    public void StartGame()
    {
        startScreen.SetActive(false);
        isGameOver = false;
        Time.timeScale = 1.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGameOver)
        {
            scoreTime += Time.deltaTime;
            if (scoreTime >= scoreInterval)
            {
                score += 1;
                scoreText.text = "Score: " + score;
                scoreTime = 0;
            }
        }
    }

    public void GameOver()
    {
        highScoreText.text = "High Score: " + highScore;
        highScoreResultText.text = "High Score: " + highScore;
        gameOverScreen.SetActive(true);
        scoreScreen.SetActive(false);
        CheckHighScore();
    }

    public void CheckHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighestScore", highScore);
            PlayerPrefs.Save();

            highScoreText.text = "High Score: " + highScore;
            highScoreResultText.text = "High Score: " + highScore;
            newRecordText.text = "New Record!";
        }
        else
        {
            newRecordText.text = "";
        }
    }

    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        isGameOver = false;
        score = 0;
    }

    public void Quit()
    {
        Application.Quit();
    }   
}
