using UnityEngine;

public class LoseTrigger : MonoBehaviour
{
    [SerializeField] GameManager gameManager;

    void OnTriggerEnter2D()
    {
        FindObjectOfType<AudioManager>().Play("CatDie");
        Time.timeScale = 0f;
        gameManager.LevelLost();
    }
}
