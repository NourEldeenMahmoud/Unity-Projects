using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;

    [Header("Chunk Settings")]
    [SerializeField] float[] lanes = { 4.6f, 0, -4.6f };
    [SerializeField] float appleSpawnChance = 0.3f;
    [SerializeField] float coinsSpawnChance = 0.5f;
    [SerializeField] float coinSeperationLength = 1.5f;

    List<int> availableLanes = new List<int> { 0, 1, 2 };

    LevelGenerator levelGenerator;
    ScoreManager scoreManager;

    void Start()
    {
        SpawnFences();
        SpawnApple();   
        SpawnCoins();

    }
    public void Init(LevelGenerator levelGenerator , ScoreManager scoreManager)
    {
        this.levelGenerator = levelGenerator;
        this.scoreManager = scoreManager;
    }
    void SpawnFences()
    {
        int fencesToSpawn = Random.Range(0, lanes.Length); 
        for (int i = 0; i < fencesToSpawn; i++)
        {
            if (availableLanes.Count == 0 )
                break;

            int selectedLane = GetSelectedLanes();
            Vector3 spawnPosision = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosision, Quaternion.identity, transform);
        }

    }
    void SpawnApple()
    {
        if (Random.value > appleSpawnChance || availableLanes.Count <= 0)
            return;
        int selectedLane = GetSelectedLanes();
        Vector3 spawnPosision = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Apple newApple = Instantiate(applePrefab, spawnPosision, Quaternion.identity, transform).GetComponent<Apple>();
        newApple.Init(levelGenerator);  

    }
    void SpawnCoins()
    {
        if (Random.value > coinsSpawnChance || availableLanes.Count <= 0)
            return;

        int selectedLane = GetSelectedLanes();

        int maxCoinsToSpawn = 6;
        int CoinsToSpawn = Random.Range(1, maxCoinsToSpawn);
        float topOfChunkZPos = transform.position.z+(coinSeperationLength*2f);

        for (int i = 0; i < CoinsToSpawn; i++)
        {
            float zOffset = topOfChunkZPos-(i * coinSeperationLength);
            Vector3 spawnPosision = new Vector3(lanes[selectedLane], transform.position.y, zOffset);
            Coin newCoing = Instantiate(coinPrefab, spawnPosision, Quaternion.identity, transform).GetComponent<Coin>();
            newCoing.Init(scoreManager);
        }

    }

    int GetSelectedLanes()
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }
}
