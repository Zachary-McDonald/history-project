using UnityEngine;

public class bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 15f;
    public int damage = 10;
    public float lifetime = 5f;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
       
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Damage the player here

            Destroy(gameObject);
            playerHealth player = other.GetComponent<playerHealth>();
            player.TakeDamage(damage);
            return;
        }
        else if(other.CompareTag("Enemy"))
        {

            Debug.Log("DAMAGED");
            Destroy(gameObject);
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            enemy.TakeDamage(damage);
            return;
        }
        else if(!other.CompareTag("Bullet"))
        {
            Destroy(gameObject);
              
        }
       
        
    }
}
