using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject instructionsPanel;

    //Khi nhấn nút "Choose Character".
    public void GoToChoosePlayer()
    {
        SceneManager.LoadScene("ChoosePlayerScreen");
    }

    //Khi nhấn nút "Instructions".
    public void ShowInstructions()
    {
        instructionsPanel.SetActive(true);
    }

    //Khi nhấn nút "X" trên bảng hướng dẫn.
    public void HideInstructions()
    {
        instructionsPanel.SetActive(false);
    }
}