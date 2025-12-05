using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class MainMenuManager : MonoBehaviour
{

    public TextMeshProUGUI modeText;
    public int daFile = 0;

    private void Start()
    {
        PlayerPrefs.SetString("SaveFile", "1");
    }

    public void OnModeButtonPressed()
    {
        daFile = (daFile + 1) % 5;

        modeText.text = "SAVEFILE: " + (daFile + 1);
        
    }
    
    public void OnPlayButtonPressed()
    {
        PlayerPrefs.SetString("SaveFile",""+daFile);
        PlayerPrefs.Save();
        SceneManager.LoadScene("GamePlay");
    }
}
