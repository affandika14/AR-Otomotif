using System.Collections;
using UnityEngine;
using Vuforia;

public class FocusCamera : MonoBehaviour
{
    void Start()
    {
        SetCameraFocus();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    void SetCameraFocus()
    {
        VuforiaBehaviour.Instance.CameraDevice.SetFocusMode(FocusMode.FOCUS_MODE_CONTINUOUSAUTO);
    }
}
