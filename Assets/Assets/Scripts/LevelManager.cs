using UnityEngine;
using UnityEngine.SceneManagement;

// Perpindahan scene. Pasang di objek "Managers" tiap level dan juga di Main Menu.
// Urutan Build Settings: 0 MainMenu, 1 Level1, 2 Level2, 3 Level3
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    void Awake() { Instance = this; }

    public void PlayGame() { LoadScene(1); }          // tombol Play di Main Menu

    public void RestartLevel() { LoadScene(SceneManager.GetActiveScene().buildIndex); }

    public void LoadNextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings) next = 0; // setelah level terakhir: menu
        LoadScene(next);
    }

    public void LoadMainMenu() { LoadScene(0); }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void LoadScene(int index)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(index);
    }
}
