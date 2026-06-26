using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 30f;
    [SerializeField] GameObject projectileHitVFX;
    Rigidbody rg;

    int damage;
    const string PLAYER_STRING = "Player";
    void Awake()
    {
        rg = GetComponent<Rigidbody>();
    }
    void Start()
    {
        rg.linearVelocity = transform.forward * speed;
    }
    public void Init(int damage)
    {
        this.damage = damage;
    }
    void OnTriggerEnter(Collider other)
    {

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        playerHealth?.TakeDamage(damage);
        Instantiate(projectileHitVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
