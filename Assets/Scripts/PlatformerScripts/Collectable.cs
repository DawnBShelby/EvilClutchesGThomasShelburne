using UnityEngine;

public class Collectable : MonoBehaviour
{

    public GameObject sfxPlayer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            gameObject.SetActive(false);
        }

    }
}