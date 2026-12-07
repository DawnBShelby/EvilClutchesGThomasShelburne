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

    private void Update() //This allows the player to pause the game with Escape and exit the pause sceen also with escape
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

    public void OpenPauseScreen() // This pauses the game and makes the continue and restart buttons appear
    {
        Time.timeScale = 0;
        tryAgainButton.SetActive(true);
        continueButton.SetActive(true);
    }
    public void Continue() //This resumes the game and disables the buttons
    {
        tryAgainButton.SetActive(false);
        continueButton.SetActive(false);
        Time.timeScale = 1;
    }

    public void RestartGame() //This code restarts the scene
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }


}
