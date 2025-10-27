using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class MainMenuManager : MonoBehaviour
{

    public TextMeshProUGUI modeText;
    public int playMode = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnModeButtonPressed()
    {
        playMode = Mathf.Abs(playMode - 1);

        if (playMode == 0)
        {
            modeText.text = "MODE: SOLO";
        }
        else if (playMode == 1) 
        {
            modeText.text = "MODE: VERSUS";
        }
    }

    //SceneManager.LoadScene("SampleScene");
    public void OnPlayButtonPressed()
    {
        SceneManager.LoadScene("GamePlay");
    }
}
