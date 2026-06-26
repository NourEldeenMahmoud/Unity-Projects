using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] float checkPointTimeExtention = 5f;
    [SerializeField] float spawnTimeDecreaseAmount = 0.2f;
    GameManager gameManager;
    ObastacleGenerator obastacleGenerator;
    const string playerTag = "Player";
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        obastacleGenerator = FindFirstObjectByType<ObastacleGenerator>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            gameManager.IncreaseTime(checkPointTimeExtention);
            obastacleGenerator.DecreaseObstacleSpawnTime(spawnTimeDecreaseAmount);
        }
    }
}
