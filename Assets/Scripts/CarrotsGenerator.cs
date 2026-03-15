using UnityEngine;
using System.Collections;

public class CarrotSpawner : MonoBehaviour
{
    public GameObject carrotPrefab;
    public int carrotsPerWave = 5;
    public float timeBetweenWaves = 3f;
    public Vector2 spawnArea = new Vector2(10f, 10f);
    public int maxCarrots = 20;

    private int currentCarrots = 0;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        while (currentCarrots < maxCarrots)
        {
            // Сколько морковок создать в этой волне
            int carrotsToSpawn = Mathf.Min(carrotsPerWave, maxCarrots - currentCarrots);

            for (int i = 0; i < carrotsToSpawn; i++)
            {
                SpawnSingleCarrot();
                yield return new WaitForSeconds(0.2f); // Небольшая задержка между морковками
            }

            currentCarrots += carrotsToSpawn;
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    void SpawnSingleCarrot()
    {
        // Локальные координаты относительно пустого объекта (Способ 1)
        float randomX = transform.position.x + Random.Range(-spawnArea.x / 2, spawnArea.x / 2);
        float randomZ = transform.position.z + Random.Range(-spawnArea.y / 2, spawnArea.y / 2);
        Vector3 spawnPosition = new Vector3(randomX, 0.5f, randomZ);

        Instantiate(carrotPrefab, spawnPosition, Quaternion.identity);
    }

    // Визуализация области спавна в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        // Рисуем прямоугольник области спавна
        Vector3 center = transform.position;
        Vector3 size = new Vector3(spawnArea.x, 0.1f, spawnArea.y);
        Gizmos.DrawWireCube(center, size);

        // Рисуем линии от центра к углам
        Vector3 corner1 = center + new Vector3(-spawnArea.x / 2, 0, -spawnArea.y / 2);
        Vector3 corner2 = center + new Vector3(spawnArea.x / 2, 0, -spawnArea.y / 2);
        Vector3 corner3 = center + new Vector3(spawnArea.x / 2, 0, spawnArea.y / 2);
        Vector3 corner4 = center + new Vector3(-spawnArea.x / 2, 0, spawnArea.y / 2);

        Gizmos.DrawLine(center, corner1);
        Gizmos.DrawLine(center, corner2);
        Gizmos.DrawLine(center, corner3);
        Gizmos.DrawLine(center, corner4);
    }
}