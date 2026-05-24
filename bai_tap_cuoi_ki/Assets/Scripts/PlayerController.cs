using UnityEngine;
using TMPro; // Thêm thư viện này để điều khiển chữ

public class PlayerController : MonoBehaviour
{
    public int playerID; 
    public Sprite[] playerFishSprites;
    
    private SpriteRenderer myRenderer;  //để thay đổi hình ảnh và lật con cá.
    public float currentSize = 0.4f; 
    public float moveSpeed = 5f;

    void Start()
    {
        myRenderer = GetComponent<SpriteRenderer>();    //Lưu lớp vỏ hình ảnh của cá.

        int fishIndex = (playerID == 1) ? CharacterData.P1SelectedFishIndex : CharacterData.P2SelectedFishIndex;
        myRenderer.sprite = playerFishSprites[fishIndex];   //Gắn cá vào khuôn.

        //Tự động update collider.
        BoxCollider2D collider = GetComponent<BoxCollider2D>();

        if (collider != null && myRenderer.sprite != null)
        {
            //Lấy kích thước thực tế của Sprite con cá và gán cho Collider.
            collider.size = myRenderer.sprite.bounds.size;
        }

        //Đặt kích thước ban đầu (Giữ nguyên X dương để không bị ngược chữ).
        transform.localScale = new Vector3(currentSize, currentSize, 1);
        myRenderer.sortingOrder = 10; 

        //Reset điểm khi bắt đầu game.
        if(playerID == 1) CharacterData.P1Score = 0;
        else CharacterData.P2Score = 0;
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        float moveX = 0;
        float moveY = 0;

        if (playerID == 1) {
            if (Input.GetKey(KeyCode.W)) moveY = 1;
            if (Input.GetKey(KeyCode.S)) moveY = -1;
            if (Input.GetKey(KeyCode.A)) moveX = -1;
            if (Input.GetKey(KeyCode.D)) moveX = 1;
        } else {
            if (Input.GetKey(KeyCode.UpArrow)) moveY = 1;
            if (Input.GetKey(KeyCode.DownArrow)) moveY = -1;
            if (Input.GetKey(KeyCode.LeftArrow)) moveX = -1;
            if (Input.GetKey(KeyCode.RightArrow)) moveX = 1;
        }

        Vector3 moveDir = new Vector3(moveX, moveY, 0).normalized;  //cá không bơi nhanh lên khi nhấn cùng lúc 2 nút.
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        //Giới hạn vùng bơi.
        float clampedY = Mathf.Clamp(transform.position.y, -2.2f, 4.5f);    //Không xuống đất dưới cát. 
        float clampedX = Mathf.Clamp(transform.position.x, -8.5f, 8.5f);
        transform.position = new Vector2(clampedX, clampedY);
        
        if (moveX > 0) 
        {
            myRenderer.flipX = false; //Hướng mặc định bên phải.
        }
        else if (moveX < 0) 
        {
            myRenderer.flipX = true; //Lật Sprite sang bên trái.
        }
    }

    //Xử lý va chạm.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyFish enemy = other.GetComponent<EnemyFish>();

            if (enemy == null) return;

            if (this.currentSize >= enemy.size) //Ăn được.
            {
                //Cộng điểm tỉ lệ với size cá ăn được.
                float points = enemy.size * 100;

                if (playerID == 1) CharacterData.P1Score += points;
                else CharacterData.P2Score += points;

                //Lớn lên tỉ lệ với size cá ăn được (hấp thụ 10% kích thước mồi).
                float growthAmount = enemy.size * 0.1f; 

                Grow(growthAmount);

                Destroy(other.gameObject); //Xóa cá ăn được.
            }
            else //Bị cá lớn ăn.
            {
                Debug.Log("Player " + playerID + " Game Over");
                gameObject.SetActive(false); //Biến mất.
            }
        }
    }

    public void Grow(float amount)
    {
        currentSize += amount;

        //Giới hạn kích thước tối đa.
        if (currentSize > 2.0f) currentSize = 2.0f; 

        transform.localScale = new Vector3(currentSize, currentSize, 1);    //Sinh trưởng.
    }
}