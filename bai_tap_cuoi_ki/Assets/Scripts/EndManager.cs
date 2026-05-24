using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{
    public TMP_Text p1ScoreText;
    public TMP_Text p2ScoreText;
    public TMP_Text winnerText;

    void Start()
    {
        //Lấy điểm từ biến Static ra hiển thị.
        float p1 = CharacterData.P1Score;
        float p2 = CharacterData.P2Score;

        p1ScoreText.text = "Player 1: " + Mathf.RoundToInt(p1);
        p2ScoreText.text = "Player 2: " + Mathf.RoundToInt(p2);

        //So sánh tìm người chiến thắng.
        if (p1 > p2) {
            winnerText.text = "PLAYER 1 WINS!";
            winnerText.color = Color.yellow;
        } else if (p2 > p1) {
            winnerText.text = "PLAYER 2 WINS!";
            winnerText.color = Color.cyan;
        } else {
            winnerText.text = "IT'S A DRAW!";
            winnerText.color = Color.white;
        }
    }

    public void BackToMenu() {
        SceneManager.LoadScene("MainMenuScreen");
    }

    public void QuitGame() {
        Application.Quit();
        Debug.Log("Game Exited");
    }
}