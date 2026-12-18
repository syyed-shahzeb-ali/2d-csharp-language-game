using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnInterval = 1f;
    public float[] lanes = { -2f, 0f, 2f };
    public float spawnY = 6f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            float x = lanes[Random.Range(0, lanes.Length)];
            Instantiate(obstaclePrefab, new Vector3(x, spawnY, 0f), Quaternion.identity);
        }
    }
}
