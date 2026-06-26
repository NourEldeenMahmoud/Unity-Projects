using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] GameObject destroyPlayerVFX;
    GameSceneManager gameSceneManager;
    void Start()
    {
        gameSceneManager = Object.FindAnyObjectByType<GameSceneManager>();
    }
    void OnTriggerEnter(Collider other)
    {
        gameSceneManager.ReloadLevel();
        Instantiate(destroyPlayerVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

}
