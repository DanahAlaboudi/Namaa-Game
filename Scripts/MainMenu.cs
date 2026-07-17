using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        PlayerPrefs.SetInt("Balance", 0);
        PlayerPrefs.SetInt("CheckedIn", 0);
        PlayerPrefs.SetInt("SalaryClaimed", 0);
        PlayerPrefs.Save();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Loading");
    }
}