using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    string MainMenu_Scene = "Main Menu Scene";

    string Level2_Scene = "Level 2 Scene";

    string Tutorial_Scene = "Tutorial Scene";

    public void GoToMainMenu()
    {
        Debug.Log("Main Menu Scene");
        SceneManager.LoadScene(MainMenu_Scene);
    }
    public void GoToTutorial()
    {
        Debug.Log("Tutorial Scene");
        SceneManager.LoadScene(Tutorial_Scene);
    }

    public void GoToLevel2()
    {
        Debug.Log("Level 2 Scene");
        SceneManager.LoadScene(Level2_Scene);
    }


    /*public void ExitApplication()
    {
        Debug.Log("Exit");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }*/
}
