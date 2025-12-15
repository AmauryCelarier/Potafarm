using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Tooltip("Nom de la scène de jeu à charger, par exemple 'GameScene'")]
    public string gameSceneName = "Scenes/SampleScene";

    public void StartGame()
    {
        Debug.Log("--- STARTGAME APPELÉE ! Tentative de chargement via index 1. ---");
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Debug.Log("Quitter le jeu...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}