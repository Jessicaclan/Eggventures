using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] GameManager gameManager;

    void OnTriggerEnter2D()
    {
        if(DoorOpen.instance.doorOpen == true)
        {
            FindObjectOfType<AudioManager>().Play("WinSound");
            Time.timeScale = 0f;
            gameManager.LevelWon();
        }
    }
}



