using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Refereces")]
    [SerializeField] CameraController cameraController;
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] GameObject chekpointChunkPrefab;
    [SerializeField] Transform chunkParent;
    [SerializeField] ScoreManager scoreManager; 

    [Header("Level Settings")]
    [SerializeField] int numberOfChunks = 12;
    [SerializeField] int checkPointChunkInterval= 8;
    [SerializeField] int chunkLength = 10;
    [SerializeField] float moveSpeed = 8;
    [SerializeField] float minMoveSpeed = 2;
    [SerializeField] float maxMoveSpeed = 20;
    [SerializeField] float minGravityZ = -22;
    [SerializeField] float maxGravityZ = -2;

    List<GameObject> chunks= new List<GameObject>();
    int chunksSpawned = 0;  
    void Start()
    {

        SpawnChunks();
    }
    void Update()
    {

        MoveChunks();
    }
    public void ChangeMoveSpeed(float SpeedAmount)
    {
        float newMoveSpeed = moveSpeed + SpeedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);
        if (newMoveSpeed != moveSpeed)
        {
            moveSpeed = newMoveSpeed;

            float newGravityZ = Physics.gravity.z - SpeedAmount;
            newGravityZ = Mathf.Clamp(newGravityZ, minGravityZ, maxGravityZ);
            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);

            cameraController.ChangeFov(SpeedAmount);

        }
    }
    void SpawnChunks()
    {
        for (int i = 0; i < numberOfChunks; i++)
        {
            SpawnChunk();
        }
    }
    void SpawnChunk()
    {

        Vector3 newPosition = new Vector3(transform.position.x, transform.position.y - 0.2f, GetzOffset());

        GameObject chunkToSpawn = ChunkToSpawn();
        GameObject newChunkGO = Instantiate(chunkToSpawn, newPosition, Quaternion.identity, chunkParent);

        chunks.Add(newChunkGO);
        Chunk newChunk = newChunkGO.GetComponent<Chunk>();
        newChunk.Init(this, scoreManager);
        chunksSpawned++;
    }

    GameObject ChunkToSpawn()
    {
        GameObject chunkToSpawn;
        if (chunksSpawned % checkPointChunkInterval == 0 && chunksSpawned!=0)
        {
            chunkToSpawn = chekpointChunkPrefab;
        }
        else
        {
            chunkToSpawn = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];

        }

        return chunkToSpawn;
    }

    float GetzOffset()
    {
        float zOffset;
        if (chunks.Count==0)
        {
            zOffset = transform.position.z;
        }
        else
        {
            zOffset = chunks[chunks.Count-1].transform.position.z + chunkLength;
        }
        return zOffset;
    }
    
    void MoveChunks()
    {
        for (int i = chunks.Count - 1; i >= 0; i--)
        {
            chunks[i].transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));
            if (chunks[i].transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                Destroy(chunks[i]);
                chunks.RemoveAt(i); 
                SpawnChunk();
            }
        }

    }
}
