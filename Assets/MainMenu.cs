// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class HyperlinkMenu : MonoBehaviour
// {
//     // Fungsi untuk pindah ke scene "Petunjuk"
//     public void PindahKePetunjuk()
//     {
//         SceneManager.LoadScene("Petunjuk");
//     }

//     // Fungsi untuk pindah ke scene "Quiz"
//     public void PindahKeQuiz()
//     {
//         SceneManager.LoadScene("Quiz");
//     }

//     // Fungsi untuk pindah ke scene "Modul"
//     public void PindahKeModul()
//     {
//         SceneManager.LoadScene("Modul");
//     }

//     // Fungsi untuk pindah ke scene "Feedback"
//     public void PindahKeFeedback()
//     {
//         SceneManager.LoadScene("Feedback");
//     }

//     // Fungsi untuk pindah ke scene "Scan AR"
//     public void PindahKeScanAR()
//     {
//         SceneManager.LoadScene("SampleScene");
//     }

//     // Fungsi untuk pindah ke scene "Download Tag"
//     public void PindahKeDownloadTag()
//     {
//         SceneManager.LoadScene("DownloadTag");
//     }

//     // Fungsi keluar dari aplikasi
//     public void KeluarAplikasi()
//     {
//         Application.Quit();
//         Debug.Log("Aplikasi ditutup");
//     }

//     // Fungsi untuk mendeteksi tombol kembali pada Android
//     void Update()
//     {
//         if (Input.GetKeyDown(KeyCode.Escape))
//         {
//             SceneManager.LoadScene("MainMenu");
//         }
//     }
// }
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HyperlinkMenu : MonoBehaviour
{
    [Header("Debug Settings")]
    public bool enableDebugLogs = true;

    // Fungsi pindah ke scene
    public void PindahKePetunjuk() => SceneManager.LoadScene("Petunjuk");
    public void PindahKeScanAR() => SceneManager.LoadScene("SampleScene");

    // Fungsi buka URL
    public void PindahKeQuiz() => OpenURLSafely("https://example.com/quiz");
    public void PindahKeFeedback() => OpenURLSafely("https://example.com/feedback");
    public void PindahKeDownloadTag()
    {
        if (!Application.isEditor && !Input.GetMouseButtonDown(0) && !Input.touchCount.Equals(1))
        {
            Debug.LogWarning("Prevented auto call - hanya buka jika klik user");
            return;
        }

        OpenURLSafely("https://drive.google.com/file/d/1RQLjbmzEd6jgmD5UqSDdgri7zSvHL0t2/view?usp=sharing");
    }
public void PindahKeModul()
{
    if (!Application.isEditor && !Input.GetMouseButtonDown(0) && !Input.touchCount.Equals(1))
    {
        Debug.LogWarning("Prevented auto call - hanya buka jika klik user");
        return;
    }

    OpenURLSafely("https://docs.google.com/presentation/d/1GwqQaiMdidrts3q1B-Ia3-fDehfaR51p/edit?usp=drivesdk&ouid=115191652844346192150&rtpof=true&sd=true");
}

    private void OpenURLSafely(string url)
    {
        try
        {
            if (enableDebugLogs)
                Debug.Log($"Mencoba membuka URL: {url}");

            if (string.IsNullOrEmpty(url))
            {
                Debug.LogError("URL kosong atau null!");
                return;
            }

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "https://" + url;
                if (enableDebugLogs)
                    Debug.Log($"URL diperbaiki menjadi: {url}");
            }

#if UNITY_WEBGL
            Application.OpenURL(url); // WebGL modern
#elif UNITY_ANDROID
            StartCoroutine(OpenURLAndroid(url));
#else
            Application.OpenURL(url); // Standar untuk Editor, iOS, Windows, Mac
#endif
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Gagal membuka URL: {e.Message}");
        }
    }

#if UNITY_ANDROID
    private IEnumerator OpenURLAndroid(string url)
    {
        yield return new WaitForEndOfFrame();

        try
        {
            using (AndroidJavaClass unityClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject currentActivity = unityClass.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", "android.intent.action.VIEW"))
            {
                AndroidJavaClass uriClass = new AndroidJavaClass("android.net.Uri");
                AndroidJavaObject uri = uriClass.CallStatic<AndroidJavaObject>("parse", url);
                intent.Call<AndroidJavaObject>("setData", uri);
                currentActivity.Call("startActivity", intent);

                if (enableDebugLogs)
                    Debug.Log("URL dibuka menggunakan Android Intent");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Gagal membuka URL dengan Intent: {e.Message}");
        }
    }
#endif

    // Fungsi keluar dari aplikasi
    public void KeluarAplikasi()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        Debug.Log("Aplikasi ditutup");
    }

    [Header("Back Button Settings")]
    public string backSceneName = "MainMenu";
    public bool enableBackButton = true;
    public bool useDoubleBackToExit = false;
    private float lastBackPressTime = 0f;
    private const float DOUBLE_BACK_PRESS_TIME = 2f;

    void Update()
    {
        if (enableBackButton)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.Escape))
                HandleBackButton();
#elif UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (enableDebugLogs)
                    Debug.Log("Back (ESC) ditekan di Editor");
                HandleBackButton();
            }
#endif
        }
    }

    private void HandleBackButton()
    {
        if (enableDebugLogs)
            Debug.Log("Tombol kembali ditekan");

        if (useDoubleBackToExit)
        {
            if (Time.time - lastBackPressTime < DOUBLE_BACK_PRESS_TIME)
                KeluarAplikasi();
            else
                lastBackPressTime = Time.time;
        }
        else
        {
            if (DoesSceneExist(backSceneName))
            {
                SceneManager.LoadScene(backSceneName);
            }
            else
            {
                Debug.LogWarning($"Scene '{backSceneName}' tidak ditemukan.");
                KeluarAplikasi();
            }
        }
    }

    private bool DoesSceneExist(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (name.Equals(sceneName, System.StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public void SetBackScene(string sceneName)
    {
        backSceneName = sceneName;
        if (enableDebugLogs)
            Debug.Log($"Scene back diubah ke: {sceneName}");
    }

    // Untuk test di tombol
    public void TestOpenURL()
    {
        OpenURLSafely("https://www.google.com");
    }
}
