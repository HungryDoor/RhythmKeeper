using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public TextMeshProUGUI highScoreText, scoreText, pauseText, resumeText, quitText;
    int scoreNumber, bestScore;
    bool activeMenu, gameOverYeah;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverYeah = false;
        activeMenu = false;
        pauseMenu.SetActive(activeMenu);
        scoreNumber = 0;
        bestScore = (DatabaseManager.Instance.LoadPlayerData(PlayerPrefs.GetString("SaveFile"))).HighScore;
        scoreText.text = "0";
        highScoreText.text = "BEST: " + bestScore;
        HitArrowManager.Instance.percentOffAlarm += UpdateScore;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightShift) && !gameOverYeah) {
            ResumeGame();
        }
    }

    public void UpdateScore(float percentOff)
    {
        percentOff = Mathf.Abs(percentOff /(-2.5f));

        if(percentOff < 1)
        {
            scoreNumber += 100 * (int)(10.1f * (1.0f - percentOff));

            if (scoreNumber > bestScore) 
            {
                highScoreText.text = "BEST: " + scoreNumber;
            }

            scoreText.text = scoreNumber.ToString();
        }

        else
        {
            gameOverYeah = true;
            pauseText.text = "GameOver!";
            resumeText.text = "Final Score:";
            quitText.text = scoreNumber.ToString();
            pauseMenu.SetActive(true);

            HitArrowManager.Instance.EndGameClear();

            DatabaseManager.Instance.SavePlayerData(scoreNumber);

            Invoke("ReturnHome", 5);

        }
    }

    public void ResumeGame()
    {
        activeMenu = !activeMenu;
        pauseMenu.SetActive(activeMenu);
        Time.timeScale = Mathf.Abs(Time.timeScale - 1.0f);
    }

    public void ReturnHome()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("MainMenu");
    }
}
