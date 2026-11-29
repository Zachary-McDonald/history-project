using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float health = 100;
    public HealthBar healthBar;

    private void Start()
    {
        if(healthBar != null)
        {
            healthBar.UpdateValue(100, health);
        }
        
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (healthBar != null)
        {
            healthBar.UpdateValue(100, health);
        }
        if (health <= 0)
        {

           Destroy(gameObject);
        }
    }
}
