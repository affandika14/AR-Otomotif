// using UnityEngine;

// public class ParticleController : MonoBehaviour
// {
//     [Header("Particle Systems")]
//     public ParticleSystem blowParticleSystem;
//     public ParticleSystem smokeParticleSystem;
//     public ParticleSystem sparkParticleSystem;
//     public ParticleSystem fireParticleSystem;
    
//     [Header("GameObject Systems")]
//     public GameObject targetGameObject;
    
//     [Header("Debug")]
//     public bool showDebugLog = true;
    
//     void Start()
//     {
//         // Pastikan semua particle systems tidak aktif di awal
//         StopAllParticles();
        
//         // Pastikan GameObject tersembunyi di awal
//         HideGameObject();
//     }
    
//     // ========== BLOW PARTICLE FUNCTIONS ==========
//     public void PlayBlowParticle()
//     {
//         if (blowParticleSystem != null)
//         {
//             blowParticleSystem.Play();
//             if (showDebugLog) Debug.Log("Blow Particle dimainkan!");
//         }
//         else
//         {
//             Debug.LogError("Blow Particle System tidak ditemukan!");
//         }
//     }
    
//     public void StopBlowParticle()
//     {
//         if (blowParticleSystem != null)
//         {
//             blowParticleSystem.Stop();
//             if (showDebugLog) Debug.Log("Blow Particle dihentikan!");
//         }
//     }
    
//     // ========== SMOKE PARTICLE FUNCTIONS ==========
//     public void PlaySmokeParticle()
//     {
//         if (smokeParticleSystem != null)
//         {
//             smokeParticleSystem.Play();
//             if (showDebugLog) Debug.Log("Smoke Particle dimainkan!");
//         }
//         else
//         {
//             Debug.LogError("Smoke Particle System tidak ditemukan!");
//         }
//     }
    
//     public void StopSmokeParticle()
//     {
//         if (smokeParticleSystem != null)
//         {
//             smokeParticleSystem.Stop();
//             if (showDebugLog) Debug.Log("Smoke Particle dihentikan!");
//         }
//     }
    
//     // ========== SPARK PARTICLE FUNCTIONS ==========
//     public void PlaySparkParticle()
//     {
//         if (sparkParticleSystem != null)
//         {
//             sparkParticleSystem.Play();
//             if (showDebugLog) Debug.Log("Spark Particle dimainkan!");
//         }
//         else
//         {
//             Debug.LogError("Spark Particle System tidak ditemukan!");
//         }
//     }
    
//     public void StopSparkParticle()
//     {
//         if (sparkParticleSystem != null)
//         {
//             sparkParticleSystem.Stop();
//             if (showDebugLog) Debug.Log("Spark Particle dihentikan!");
//         }
//     }
    
//     // ========== FIRE PARTICLE FUNCTIONS ==========
//     public void PlayFireParticle()
//     {
//         if (fireParticleSystem != null)
//         {
//             fireParticleSystem.Play();
//             if (showDebugLog) Debug.Log("Fire Particle dimainkan!");
//         }
//         else
//         {
//             Debug.LogError("Fire Particle System tidak ditemukan!");
//         }
//     }
    
//     public void StopFireParticle()
//     {
//         if (fireParticleSystem != null)
//         {
//             fireParticleSystem.Stop();
//             if (showDebugLog) Debug.Log("Fire Particle dihentikan!");
//         }
//     }
    
//     // ========== GAMEOBJECT FUNCTIONS ==========
//     public void ShowGameObject()
//     {
//         if (targetGameObject != null)
//         {
//             targetGameObject.SetActive(true);
//             if (showDebugLog) Debug.Log("GameObject ditampilkan!");
//         }
//         else
//         {
//             Debug.LogError("Target GameObject tidak ditemukan!");
//         }
//     }
    
//     public void HideGameObject()
//     {
//         if (targetGameObject != null)
//         {
//             targetGameObject.SetActive(false);
//             if (showDebugLog) Debug.Log("GameObject disembunyikan!");
//         }
//     }
    
//     public void ToggleGameObject()
//     {
//         if (targetGameObject != null)
//         {
//             bool isActive = targetGameObject.activeSelf;
//             targetGameObject.SetActive(!isActive);
//             if (showDebugLog) 
//             {
//                 Debug.Log($"GameObject {(!isActive ? "ditampilkan" : "disembunyikan")}!");
//             }
//         }
//         else
//         {
//             Debug.LogError("Target GameObject tidak ditemukan!");
//         }
//     }
    
//     // ========== UTILITY FUNCTIONS ==========
//     // Play semua particles sekaligus
//     public void PlayAllParticles()
//     {
//         PlayBlowParticle();
//         PlaySmokeParticle();
//         PlaySparkParticle();
//         PlayFireParticle();
//     }
    
//     // Stop semua particles sekaligus
//     public void StopAllParticles()
//     {
//         StopBlowParticle();
//         StopSmokeParticle();
//         StopSparkParticle();
//         StopFireParticle();
        
//         if (showDebugLog)
//         {
//             Debug.Log("Semua particles dihentikan!");
//         }
//     }
    
//     // Play semua effects (particles + show gameobject)
//     public void PlayAllEffects()
//     {
//         PlayAllParticles();
//         ShowGameObject();
        
//         if (showDebugLog)
//         {
//             Debug.Log("Semua effects dimainkan!");
//         }
//     }
    
//     // Stop/hide semua effects
//     public void StopAllEffects()
//     {
//         StopAllParticles();
//         HideGameObject();
        
//         if (showDebugLog)
//         {
//             Debug.Log("Semua effects dihentikan!");
//         }
//     }
// }
// using UnityEngine;
// using System.Collections;

// public class ParticleController : MonoBehaviour
// {
//     [Header("Particle Systems")]
//     public ParticleSystem blowParticleSystem;
//     public ParticleSystem smokeParticleSystem;
//     public ParticleSystem sparkParticleSystem;
//     public ParticleSystem fireParticleSystem;

//     [Header("GameObject Systems")]
//     public GameObject targetGameObject;

//     [Header("Color Changing Object")]
//     public GameObject colorChangeGameObject;
//     public float colorChangeDuration = 1f;

//     [Header("Debug")]
//     public bool showDebugLog = true;

//     private Coroutine colorFadeCoroutine;

//     void Start()
//     {
//         StopAllParticles();
//         HideGameObject();
//     }

//     // ========== PARTICLE FUNCTIONS ==========
//     public void PlayBlowParticle() { if (blowParticleSystem != null) blowParticleSystem.Play(); }
//     public void StopBlowParticle() { if (blowParticleSystem != null) blowParticleSystem.Stop(); }

//     public void PlaySmokeParticle() { if (smokeParticleSystem != null) smokeParticleSystem.Play(); }
//     public void StopSmokeParticle() { if (smokeParticleSystem != null) smokeParticleSystem.Stop(); }

//     public void PlaySparkParticle() { if (sparkParticleSystem != null) sparkParticleSystem.Play(); }
//     public void StopSparkParticle() { if (sparkParticleSystem != null) sparkParticleSystem.Stop(); }

//     public void PlayFireParticle() { if (fireParticleSystem != null) fireParticleSystem.Play(); }
//     public void StopFireParticle() { if (fireParticleSystem != null) fireParticleSystem.Stop(); }

//     public void PlayAllParticles()
//     {
//         PlayBlowParticle();
//         PlaySmokeParticle();
//         PlaySparkParticle();
//         PlayFireParticle();
//         if (showDebugLog) Debug.Log("Semua particle dimainkan.");
//     }

//     public void StopAllParticles()
//     {
//         StopBlowParticle();
//         StopSmokeParticle();
//         StopSparkParticle();
//         StopFireParticle();
//         if (showDebugLog) Debug.Log("Semua particle dihentikan.");
//     }

//     // ========== GAMEOBJECT FUNCTIONS ==========
//     public void ShowGameObject()
//     {
//         if (targetGameObject != null)
//         {
//             targetGameObject.SetActive(true);
//             if (showDebugLog) Debug.Log("GameObject ditampilkan.");
//         }
//     }

//     public void HideGameObject()
//     {
//         if (targetGameObject != null)
//         {
//             targetGameObject.SetActive(false);
//             if (showDebugLog) Debug.Log("GameObject disembunyikan.");
//         }
//     }

//     public void ToggleGameObject()
//     {
//         if (targetGameObject != null)
//         {
//             bool isActive = targetGameObject.activeSelf;
//             targetGameObject.SetActive(!isActive);
//             if (showDebugLog) Debug.Log($"GameObject {(isActive ? "disembunyikan" : "ditampilkan")}.");
//         }
//     }

//     public void PlayAllEffects()
//     {
//         PlayAllParticles();
//         ShowGameObject();
//     }

//     public void StopAllEffects()
//     {
//         StopAllParticles();
//         HideGameObject();
//     }

//     // ========== COLOR FADE FUNCTIONS (via HEX) ==========
//     public void SetFadeStartColorHex(string hex)
//     {
//         if (colorChangeGameObject == null) return;
//         Renderer rend = colorChangeGameObject.GetComponent<Renderer>();
//         if (rend == null) return;

//         if (ColorUtility.TryParseHtmlString(hex, out Color parsedColor))
//         {
//             rend.material.color = parsedColor;
//             if (showDebugLog) Debug.Log("Set warna awal (langsung): " + hex);
//         }
//         else
//         {
//             Debug.LogWarning("Warna HEX tidak valid untuk awal: " + hex);
//         }
//     }

//     public void SetFadeEndColorHex(string hex)
//     {
//         if (colorChangeGameObject == null) return;
//         Renderer rend = colorChangeGameObject.GetComponent<Renderer>();
//         if (rend == null) return;

//         if (ColorUtility.TryParseHtmlString(hex, out Color targetColor))
//         {
//             if (colorFadeCoroutine != null)
//                 StopCoroutine(colorFadeCoroutine);
//             colorFadeCoroutine = StartCoroutine(FadeToColor(rend, rend.material.color, targetColor));
//             if (showDebugLog) Debug.Log("Mulai transisi ke warna akhir: " + hex);
//         }
//         else
//         {
//             Debug.LogWarning("Warna HEX tidak valid untuk akhir: " + hex);
//         }
//     }

//     private IEnumerator FadeToColor(Renderer rend, Color fromColor, Color toColor)
//     {
//         float elapsed = 0f;
//         while (elapsed < colorChangeDuration)
//         {
//             rend.material.color = Color.Lerp(fromColor, toColor, elapsed / colorChangeDuration);
//             elapsed += Time.deltaTime;
//             yield return null;
//         }
//         rend.material.color = toColor;

//         if (showDebugLog) Debug.Log("Transisi warna selesai.");
//     }
// }
using UnityEngine;
using System.Collections;

public class ParticleController : MonoBehaviour
{
    [Header("Particle Systems")]
    public ParticleSystem blowParticleSystem;
    public ParticleSystem smokeParticleSystem;
    public ParticleSystem smokeParticleSystem2;
    public ParticleSystem smokeParticleSystem3;
    public ParticleSystem smokeParticleSystem4; // Added
    public ParticleSystem sparkParticleSystem;
    public ParticleSystem fireParticleSystem;

    [Header("GameObject Systems")]
    public GameObject targetGameObject;

    [Header("Color Changing Object")]
    public GameObject colorChangeGameObject;
    public float colorChangeDuration = 1f;

    [Header("Debug")]
    public bool showDebugLog = true;

    private Coroutine colorFadeCoroutine;

    void Start()
    {
        StopAllParticles();
        HideGameObject();
    }

    // ========== PARTICLE FUNCTIONS ==========
    public void PlayBlowParticle() { if (blowParticleSystem != null) blowParticleSystem.Play(); }
    public void StopBlowParticle() { if (blowParticleSystem != null) blowParticleSystem.Stop(); }

    public void PlaySmokeParticle() { if (smokeParticleSystem != null) smokeParticleSystem.Play(); }
    public void StopSmokeParticle() { if (smokeParticleSystem != null) smokeParticleSystem.Stop(); }

    public void PlaySmokeParticle2() { if (smokeParticleSystem2 != null) smokeParticleSystem2.Play(); }
    public void StopSmokeParticle2() { if (smokeParticleSystem2 != null) smokeParticleSystem2.Stop(); }

    public void PlaySmokeParticle3() { if (smokeParticleSystem3 != null) smokeParticleSystem3.Play(); }
    public void StopSmokeParticle3() { if (smokeParticleSystem3 != null) smokeParticleSystem3.Stop(); }

    // Added functions for the new smoke particle system
    public void PlaySmokeParticle4() { if (smokeParticleSystem4 != null) smokeParticleSystem4.Play(); }
    public void StopSmokeParticle4() { if (smokeParticleSystem4 != null) smokeParticleSystem4.Stop(); }

    public void PlaySparkParticle() { if (sparkParticleSystem != null) sparkParticleSystem.Play(); }
    public void StopSparkParticle() { if (sparkParticleSystem != null) sparkParticleSystem.Stop(); }

    public void PlayFireParticle() { if (fireParticleSystem != null) fireParticleSystem.Play(); }
    public void StopFireParticle() { if (fireParticleSystem != null) fireParticleSystem.Stop(); }

    public void PlayAllParticles()
    {
        PlayBlowParticle();
        PlaySmokeParticle();
        PlaySmokeParticle2();
        PlaySmokeParticle3();
        PlaySmokeParticle4(); // Added
        PlaySparkParticle();
        PlayFireParticle();
        if (showDebugLog) Debug.Log("Semua particle dimainkan.");
    }

    public void StopAllParticles()
    {
        StopBlowParticle();
        StopSmokeParticle();
        StopSmokeParticle2();
        StopSmokeParticle3();
        StopSmokeParticle4(); // Added
        StopSparkParticle();
        StopFireParticle();
        if (showDebugLog) Debug.Log("Semua particle dihentikan.");
    }

    // ========== GAMEOBJECT FUNCTIONS ==========
    public void ShowGameObject()
    {
        if (targetGameObject != null)
        {
            targetGameObject.SetActive(true);
            if (showDebugLog) Debug.Log("GameObject ditampilkan.");
        }
    }

    public void HideGameObject()
    {
        if (targetGameObject != null)
        {
            targetGameObject.SetActive(false);
            if (showDebugLog) Debug.Log("GameObject disembunyikan.");
        }
    }

    public void ToggleGameObject()
    {
        if (targetGameObject != null)
        {
            bool isActive = targetGameObject.activeSelf;
            targetGameObject.SetActive(!isActive);
            if (showDebugLog) Debug.Log($"GameObject {(isActive ? "disembunyikan" : "ditampilkan")}.");
        }
    }

    public void PlayAllEffects()
    {
        PlayAllParticles();
        ShowGameObject();
    }

    public void StopAllEffects()
    {
        StopAllParticles();
        HideGameObject();
    }

    // ========== COLOR FADE FUNCTIONS (via HEX) ==========
    public void SetFadeStartColorHex(string hex)
    {
        if (colorChangeGameObject == null) return;
        Renderer rend = colorChangeGameObject.GetComponent<Renderer>();
        if (rend == null) return;

        if (ColorUtility.TryParseHtmlString(hex, out Color parsedColor))
        {
            rend.material.color = parsedColor;
            if (showDebugLog) Debug.Log("Set warna awal (langsung): " + hex);
        }
        else
        {
            Debug.LogWarning("Warna HEX tidak valid untuk awal: " + hex);
        }
    }

    public void SetFadeEndColorHex(string hex)
    {
        if (colorChangeGameObject == null) return;
        Renderer rend = colorChangeGameObject.GetComponent<Renderer>();
        if (rend == null) return;

        if (ColorUtility.TryParseHtmlString(hex, out Color targetColor))
        {
            if (colorFadeCoroutine != null)
                StopCoroutine(colorFadeCoroutine);
            colorFadeCoroutine = StartCoroutine(FadeToColor(rend, rend.material.color, targetColor));
            if (showDebugLog) Debug.Log("Mulai transisi ke warna akhir: " + hex);
        }
        else
        {
            Debug.LogWarning("Warna HEX tidak valid untuk akhir: " + hex);
        }
    }

    private IEnumerator FadeToColor(Renderer rend, Color fromColor, Color toColor)
    {
        float elapsed = 0f;
        while (elapsed < colorChangeDuration)
        {
            rend.material.color = Color.Lerp(fromColor, toColor, elapsed / colorChangeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        rend.material.color = toColor;

        if (showDebugLog) Debug.Log("Transisi warna selesai.");
    }
}