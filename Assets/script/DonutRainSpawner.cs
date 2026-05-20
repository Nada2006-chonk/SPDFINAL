using UnityEngine;

public class DonutRainSpawner : MonoBehaviour
{
    public GameObject donutPrefab;

    public float spawnRate = 0.2f;
    public float spawnWidth = 10f;
    public float spawnHeight = 6f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnDonut();
            timer = 0f;
        }
    }

    void SpawnDonut()
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-spawnWidth, spawnWidth),
            spawnHeight,
            0f
        );

        Instantiate(donutPrefab, spawnPos, Quaternion.identity);
    }
}