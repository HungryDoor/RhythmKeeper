using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public TextMeshProUGUI scoreText, pauseText, resumeText, quitText;
    int scoreNumber;
    bool activeMenu, gameOverYeah;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverYeah = false;
        activeMenu = false;
        pauseMenu.SetActive(activeMenu);
        scoreNumber = 0;
        scoreText.text = "0";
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
