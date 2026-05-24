using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public float spawnRate = 1.5f;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;    //Cộng dồn thời gian trôi qua của mỗi khung hình.

        if (timer >= spawnRate)
        {
            SpawnEnemy();

            timer = 0;
        }
    }

    void SpawnEnemy()
    {
        //Chọn random loại cá.
        int index = Random.Range(0, enemyPrefabs.Length);
        
        //Chọn cạnh xuất hiện (Trái/Phải).
        bool fromRight = Random.value > 0.5f;
        float spawnX = fromRight ? 11f : -11f;
        
        //Chọn độ cao (Y) - Tránh mặt cát, đất (từ -2.0 đến 4.5).
        float spawnY = Random.Range(-2.0f, 4.5f);
        
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);
        GameObject enemyObj = Instantiate(enemyPrefabs[index], spawnPos, Quaternion.identity);
        enemyObj.transform.parent = this.transform; //Gom tất cả cá con vào trong đối tượng EnemySpawner ở cửa sổ Hierarchy cho gọn.
        
        //Thiết lập Size ngẫu nhiên.
        float randSize = Random.Range(0.2f, 2.7f);

        //Áp dụng Difficulty Mode.
        float baseSpeed = Random.Range(2f, 4f);
        float finalSpeed = baseSpeed * CharacterData.EnemySpeedMultiplier;
        
        //EnemyFish.cs
        EnemyFish script = enemyObj.GetComponent<EnemyFish>();
        script.Setup(randSize, finalSpeed, !fromRight);
    }
}