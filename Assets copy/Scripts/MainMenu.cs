using UnityEngine;
using UnityEngine.SceneManagement;
public class NewMonoBehaviourScript : MonoBehaviour
{
    public void goToScene(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }
    public void QuitApp()
    {
        Application.Quit();
        Debug.Log("Application has quit");
    }
    public void Inspect()
    {
        Transform newGameTransform = transform.Find("New Game");
        Transform menu2Transform = transform.Find("menu 2");

        if (menu2Transform != null)
        {
            menu2Transform.gameObject.SetActive(true); // Enable "Menu 2"
        }
        else
        {
            Debug.LogWarning("Menu 2 object not found");
        }

        if (newGameTransform != null)
        {
            newGameTransform.gameObject.SetActive(false); // Disable "New Game"
        }
        else
        {
            Debug.LogWarning("New Game object not found");
        }

        this.enabled = false;
    }
    public void CustomPosition(string SceneName)
    {
        SceneManager.LoadScene(SceneName); 
    }
}
