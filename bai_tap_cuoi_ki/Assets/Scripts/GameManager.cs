using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject player1;
    public GameObject player2;
    
    private bool isGameOver = false;

    void Update()
    {
        if (isGameOver) return;

        //Nếu cả hai người chơi đều đã bị ăn (setActive = false -> activeInHierarchy = false).
        if (!player1.activeInHierarchy && !player2.activeInHierarchy)
        {
            isGameOver = true;

            //Đợi 2 giây rồi mới chuyển màn để người chơi kịp nhận ra mình đã thua.
            Invoke("GoToEndScene", 2f);
        }
    }

    void GoToEndScene()
    {
        SceneManager.LoadScene("EndScreen");
    }
}