using UnityEngine;

public class playerHealth : MonoBehaviour
{
    public float health = 100;
    public HealthBar healthBar;
    

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log(health);
        healthBar.UpdateValue(100, health);
        {

            Debug.Log("Death");
        }
    }
}
