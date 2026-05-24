using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CharacterSelectionManager : MonoBehaviour
{
    [Header("Fish Slots")]
    public RectTransform[] fishSlots;

    [Header("Cursors")]
    public RectTransform cursorP1;
    public RectTransform cursorP2;

    [Header("Ready Status UI")]
    public TMP_Text  p1ReadyText;
    public TMP_Text  p2ReadyText;
    public Button playButton;

    [Header("Difficulty UI")]
    public GameObject difficultyPanel;
    public TMP_Text difficultyStatusText;

    private int p1Index = 0;
    private int p2Index = 0;
    private bool isP1Ready = false;
    private bool isP2Ready = false;
    private bool isDiffChosen = false;  //Đã chọn mode chưa?

    void Start()
    {
        playButton.interactable = false;    //Khóa không cho bấm nút Play.
        difficultyPanel.SetActive(false);
        UpdateCursorPositions();            //Đặt 2 khung vào con cá đầu tiên.

        //Đảm bảo mọi thứ đều reset về false khi vào màn hình này.
        isDiffChosen = false;
    }

    void Update()
    {
        HandleInputs();
        CheckReadyToPlay(); //Kiểm tra liên tục để mở nút Play.
    }

    void HandleInputs()
    {
        //Người chơi 1: (A - D, Ready: F).
        if (!isP1Ready)
        {
            if (Input.GetKeyDown(KeyCode.A) && p1Index > 0) { p1Index--; UpdateCursorPositions(); }
            if (Input.GetKeyDown(KeyCode.D) && p1Index < fishSlots.Length - 1) { p1Index++; UpdateCursorPositions(); }
            if (Input.GetKeyDown(KeyCode.F)) { isP1Ready = true; p1ReadyText.text = "P1 READY!"; p1ReadyText.color = Color.white; }
        }

        //Người chơi 2: (Left - Right, Ready: J).
        if (!isP2Ready)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) && p2Index > 0) { p2Index--; UpdateCursorPositions(); }
            if (Input.GetKeyDown(KeyCode.RightArrow) && p2Index < fishSlots.Length - 1) { p2Index++; UpdateCursorPositions(); }
            if (Input.GetKeyDown(KeyCode.J)) { isP2Ready = true; p2ReadyText.text = "P2 READY!"; p2ReadyText.color = Color.white; }
        }
    }

    void UpdateCursorPositions()
    {
        //Di chuyển khung đến vị trí của con cá đang chọn.
        cursorP1.position = fishSlots[p1Index].position;
        cursorP2.position = fishSlots[p2Index].position;

        //Xử lý khi 2 người trùng ô: 
        //Khung P2 sẽ hơi nhỏ hơn để lộ khung P1.
        if (p1Index == p2Index)
        {
            cursorP2.localScale = new Vector3(0.8f, 0.8f, 1f);  //Nhỏ lại một tí.
        }
        else
        {
            cursorP2.localScale = new Vector3(1f, 1f, 1f);  //Trở lại bình thường.
        }
    }

    public void OpenDifficultyPanel() {
        difficultyPanel.SetActive(true);
    }

    public void SelectDifficulty(float multiplier) {

        CharacterData.EnemySpeedMultiplier = multiplier;

        isDiffChosen = true;

        difficultyPanel.SetActive(false);

        //Hiển thị mode đã chọn lên màn hình.
        if (multiplier < 1f) difficultyStatusText.text = "Mode: Easy";
        else if (multiplier > 1f) difficultyStatusText.text = "Mode: Hard";
        else difficultyStatusText.text = "Mode: Normal";
    }

    void CheckReadyToPlay() {

        //Điều kiện: P1 Ready + P2 Ready + Đã chọn độ khó.
        if (isP1Ready && isP2Ready && isDiffChosen) {
            playButton.interactable = true;
        }
    }

    public void OnPlayButtonClick()
    {
        CharacterData.P1SelectedFishIndex = p1Index;
        CharacterData.P2SelectedFishIndex = p2Index;

        SceneManager.LoadScene("Gameplay");
    }
}