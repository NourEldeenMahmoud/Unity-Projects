using System.Collections;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] GameObject robottPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] float spawnTime = 5f;

    PlayerHealth player;
    void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (player)
        {
            Instantiate(robottPrefab, spawnPoint.transform.position, spawnPoint.rotation);
            yield return new WaitForSeconds(spawnTime); 
        }
    }
}
