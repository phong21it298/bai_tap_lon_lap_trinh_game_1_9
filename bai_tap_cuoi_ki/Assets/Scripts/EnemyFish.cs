using UnityEngine;

public class EnemyFish : MonoBehaviour
{
    public float speed;
    public float size;  //Để so sánh với người chơi.
    private SpriteRenderer sr;  //Quản lý ảnh cá, để lật sang trái/phải.

    void Awake() {
        sr = GetComponent<SpriteRenderer>();    //Lưu lớp vỏ hình ảnh của cá.
    }

    void Update()
    {
        //Cá bơi theo hướng đã định.
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        //Tự hủy nếu bơi ra khỏi màn hình.
        if (Mathf.Abs(transform.position.x) > 12f) Destroy(gameObject);
    }

    public void Setup(float randSize, float randSpeed, bool moveRight)
    {
        size = randSize;
        speed = randSpeed;
        transform.localScale = new Vector3(size, size, 1);

        if (moveRight) {
            //Xuất phát từ trái bơi sang phải
            sr.flipX = false; 
        } else {
            //Xuất phát từ phải bơi sang trái.
            speed = -randSpeed; //Đổi vận tốc sang âm.
            sr.flipX = true;    //Lật mặt sang trái.
        }
    }
}