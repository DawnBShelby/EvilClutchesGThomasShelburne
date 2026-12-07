using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScreen : MonoBehaviour
{

    public static PauseScreen instance;
    [SerializeField] private GameObject tryAgainButton; // This creates the ability to link a button to the RestartGame function
    [SerializeField] private GameObject continueButton;
    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        if (Time.timeScale == 1 && Input.GetKeyDown(KeyCode.Escape))
        {
            OpenPauseScreen();
        }
        else if (Time.timeScale == 0 && Input.GetKeyDown(KeyCode.Escape))
        {
            Continue();
        }
    }

    public void OpenPauseScreen() // This funtion ends the game and allows for the "Restart" Button to appear
    {
        Time.timeScale = 0;
        tryAgainButton.SetActive(true);
        continueButton.SetActive(true);
    }

    public void RestartGame() // This code restarts the scene
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void Continue()
    {
        tryAgainButton.SetActive(false);
        continueButton.SetActive(false);
        Time.timeScale = 1;
    }

}
