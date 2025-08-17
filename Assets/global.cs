using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalNavigation : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";

    public void GoToHome()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void GoBack()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // {
    //     // Pastikan Anda menangani logika ini sesuai struktur urutan scene Anda.
    //     int currentIndex = SceneManager.GetActiveScene().buildIndex;
    //     if (currentIndex > 0)
    //     {
    //         SceneManager.LoadScene(currentIndex - 1);
    //     }
    // }

    public void ExitApp()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
