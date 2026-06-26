using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX;
    [SerializeField] int HitPoints = 100;
    [SerializeField] int ScoreValue = 100;
    Scoreboard scoreboard;
    
    void Start()
    {
        scoreboard = Object.FindAnyObjectByType<Scoreboard>();
        
        // Debug: Check collider
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogError($"[Enemy] {gameObject.name} has NO Collider!");
        }
        else
        {
            Debug.Log($"[Enemy] {gameObject.name} has {col.GetType().Name}, isTrigger: {col.isTrigger}");
        }
    }
    
    void OnParticleCollision(GameObject other)
    {
        Debug.Log($"[Enemy] {gameObject.name} hit by {other.name}");
        ProcessHit();
    }
    
    void ProcessHit()
    {
        HitPoints -= 25;
        Debug.Log($"[Enemy] {gameObject.name} - HitPoints: {HitPoints}");
        if (HitPoints <= 0)
        {
            scoreboard.AddScore(ScoreValue);
            DestroyEnemy();
        }
    }
    
    void DestroyEnemy()
    {
        Instantiate(destroyedVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
