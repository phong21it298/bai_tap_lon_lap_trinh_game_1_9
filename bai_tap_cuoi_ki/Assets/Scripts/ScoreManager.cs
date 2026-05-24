using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text p1ScoreText;
    public TMP_Text p2ScoreText;

    void Update()
    {
        //Cập nhật điểm từ biến trong CharacterData lên màn hình mỗi khung hình.
        p1ScoreText.text = "P1 Score: " + Mathf.RoundToInt(CharacterData.P1Score);  //Làm tròn số float.
        p2ScoreText.text = "P2 Score: " + Mathf.RoundToInt(CharacterData.P2Score);
    }
}