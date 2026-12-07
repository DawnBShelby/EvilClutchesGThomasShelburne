using UnityEngine;
using UnityEngine.Rendering.Universal;

public class VictoryFruit : MonoBehaviour
{
    public GameObject sfxPlayer;
    public GameObject restartButton;
    public GameObject victoryText;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OpenVictoryScreen();
        }
    }
    public void OpenVictoryScreen()
    {
        Time.timeScale = 0;
        restartButton.SetActive(true);
        victoryText.SetActive(true);
    }
}
