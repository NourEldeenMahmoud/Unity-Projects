using System.Collections;
using UnityEngine;

public class ObastacleGenerator : MonoBehaviour
{
    [SerializeField] GameObject[] obstaclePrefabs;
    [SerializeField] Transform obsacleParent;

    [SerializeField] float minObstacleSpawnTime=0.2f;
    [SerializeField] float spawnInterval = 0.5f;
    [SerializeField] float spawnRangeX = 4f;

    void Start()
    {
        StartCoroutine(SpwanObstacleRoutine());
    }
    public void DecreaseObstacleSpawnTime(float decreaseAmount)
    {
        spawnInterval -= decreaseAmount;
        if (spawnInterval < minObstacleSpawnTime)
        {
            spawnInterval = minObstacleSpawnTime;
        }
    }
    IEnumerator SpwanObstacleRoutine()
    {
        //int Count = 0;
        while (true)
        {
            GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Vector3 spawnPosision= new Vector3(Random.Range(-spawnRangeX, spawnRangeX), transform.position.y, transform.position.z);
            yield return new WaitForSeconds(spawnInterval);
            Instantiate(obstaclePrefab, spawnPosision, Random.rotation,obsacleParent);
            //Count++;

        }
    }
}
