using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RPMController : MonoBehaviour
{
    [Header("Animator & Audio")]
    public Animator engineAnimator;
    public AudioSource engineAudio;

    [Header("UI Teks")]
    public TMP_Text rpmText;

    [Header("Tombol RPM & Engine")]
    public Button increaseRPMButton;
    public Button decreaseRPMButton;
    public Button engineToggleButton;
    public TMP_Text engineToggleText; // Opsional, ubah teks jadi "Start"/"Stop"

    [Header("Parameter RPM")]
    public float baseRPM = 1000f;
    public float rpmStep = 250f;
    public float minRPM = 500f;
    public float maxRPM = 9000f;

    private float currentRPM;
    private bool engineRunning = false;

    [Header("Katup Angin (Air Valve)")]
    public Transform katupAngin;
    public float maxKatupAngle = 90f;

    void Start()
    {
        currentRPM = baseRPM;
        UpdateUI();
        UpdateAnimatorSpeed();
        UpdateKatupAngin();
        SetEngineState(false); // Engine off saat start

        increaseRPMButton.onClick.AddListener(IncreaseRPM);
        decreaseRPMButton.onClick.AddListener(DecreaseRPM);
        engineToggleButton.onClick.AddListener(ToggleEngine);
    }

    void IncreaseRPM()
    {
        if (!engineRunning) return;

        currentRPM = Mathf.Min(currentRPM + rpmStep, maxRPM);
        UpdateUI();
        UpdateAnimatorSpeed();
        UpdateKatupAngin();
    }

    void DecreaseRPM()
    {
        if (!engineRunning) return;

        currentRPM = Mathf.Max(currentRPM - rpmStep, minRPM);
        UpdateUI();
        UpdateAnimatorSpeed();
        UpdateKatupAngin();
    }

    void ToggleEngine()
    {
        engineRunning = !engineRunning;
        SetEngineState(engineRunning);
    }

    void SetEngineState(bool isOn)
    {
        if (engineAnimator != null)
            engineAnimator.enabled = isOn;

        if (engineAudio != null)
        {
            if (isOn)
            {
                engineAudio.Play();
                engineAudio.pitch = currentRPM / baseRPM;
            }
            else
            {
                engineAudio.Stop();
            }
        }

        if (engineToggleText != null)
            engineToggleText.text = isOn ? "Stop Engine" : "Start Engine";
    }

    void UpdateUI()
    {
        if (rpmText != null)
        {
            rpmText.text = engineRunning ? currentRPM.ToString("F0") + " RPM" : "Engine Off";
        }
    }

    void UpdateAnimatorSpeed()
    {
        if (engineAnimator != null)
        {
            engineAnimator.speed = currentRPM / baseRPM;
        }

        if (engineAudio != null && engineAudio.isPlaying)
        {
            engineAudio.pitch = currentRPM / baseRPM;
        }
    }

    void UpdateKatupAngin()
    {
        if (katupAngin != null)
        {
            float angle = Mathf.Lerp(0, maxKatupAngle, (currentRPM - minRPM) / (maxRPM - minRPM));
            Vector3 rotation = katupAngin.localEulerAngles;
            rotation.x = angle;
            katupAngin.localEulerAngles = rotation;
        }
    }
}
