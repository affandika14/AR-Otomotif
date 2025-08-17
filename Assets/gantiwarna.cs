using System.Collections;
using UnityEngine;

public class ColorLerp : MonoBehaviour
{
    public GameObject targetObject;            // Objek anak yang akan diubah warnanya
    public Color DefaultColor = Color.white;
    public Color HighlightColor = Color.green;
    public float LerpSpeed = 1;

    private Material _mat;

    private void Start()
    {
        if (targetObject == null)
        {
            Debug.LogError("Target Object belum ditentukan!");
            return;
        }

        Renderer renderer = targetObject.GetComponent<Renderer>();
        if (renderer == null)
        {
            renderer = targetObject.GetComponentInChildren<Renderer>();
        }

        if (renderer == null)
        {
            Debug.LogError("Renderer tidak ditemukan di target object!");
            return;
        }

        _mat = renderer.material;
        DefaultColor = _mat.GetColor("_Color");

        StartCoroutine(UpdateColor());
    }

    private void OnEnable()
    {
        if (targetObject != null)
        {
            StartCoroutine(UpdateColor());
        }
    }

    private IEnumerator UpdateColor()
    {
        Color lerpedColor = Color.white;
        float currentTime = 0;

        while (this.enabled)
        {
            lerpedColor = Color.Lerp(
                DefaultColor,
                HighlightColor,
                Mathf.PingPong(currentTime += (Time.deltaTime * LerpSpeed), 1)
            );

            _mat.SetColor("_Color", lerpedColor);

            yield return new WaitForEndOfFrame();
        }

        _mat.SetColor("_Color", DefaultColor);
    }
}
