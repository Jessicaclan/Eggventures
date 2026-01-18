using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject completeLevelUI;
    [SerializeField] private GameObject LostLevelUI;


    public void ToggleAudio()
    {
        if(AudioListener.volume == 1)
        {
            AudioListener.volume = 0;
        }
        else
        {
            AudioListener.volume = 1;
        }
           
    }


    public void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.L))
        {
            completeLevelUI.SetActive(true);
        }
    }


    public void LevelWon()
    {
        completeLevelUI.SetActive(true);
    }

   public void LevelLost()
    {
        LostLevelUI.SetActive(true);
    }


    public void GetSceneSetScene()
    {
        Scene currentScene = SceneManager.GetActiveScene(); // s�tter currentScene til den scene spillet er p�
        int n = currentScene.buildIndex; // Giver det nummer p� den scene der er indl�st og s�tter til n
        n++;
        SceneManager.LoadScene(n); // Loader Scene n
        Time.timeScale = 1f;
    }

    public void ReloadCurrentScene() //Genindl�ser den samme scene som man er p�.
    {
        Scene currentScene = SceneManager.GetActiveScene();
        int n = currentScene.buildIndex;
        SceneManager.LoadScene(n);
        Time.timeScale = 1f;
    }

    //Menu
    public void StartMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }

}

    
