using UnityEngine;
using UnityEngine.UI;

public class ImageController : MonoBehaviour
{
    public GameObject[] imageObjects;      // 5 UI Image
    public Button nextButton;
    public Button previousButton;

    private int currentIndex = 0;

    void Start()
    {
        ShowOnlyImage(currentIndex);

        // Pastikan tombol terhubung
        nextButton.onClick.AddListener(NextImage);
        previousButton.onClick.AddListener(PreviousImage);
    }

    void ShowOnlyImage(int index)
    {
        for (int i = 0; i < imageObjects.Length; i++)
        {
            imageObjects[i].SetActive(i == index);
        }

        previousButton.interactable = (index > 0);
        nextButton.interactable = (index < imageObjects.Length - 1);
    }

    void NextImage()
    {
        Debug.Log("Next clicked"); // Cek di console
        if (currentIndex < imageObjects.Length - 1)
        {
            currentIndex++;
            ShowOnlyImage(currentIndex);
        }
    }

    void PreviousImage()
    {
        Debug.Log("Previous clicked"); // Cek di console
        if (currentIndex > 0)
        {
            currentIndex--;
            ShowOnlyImage(currentIndex);
        }
    }
}
