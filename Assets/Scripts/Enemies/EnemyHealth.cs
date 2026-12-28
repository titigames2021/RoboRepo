using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private int currentHealth;
    public void TakeDamage(int damage)
    {
        if (currentHealth > damage)
        {
            currentHealth -= damage;
        }
        else
        {
            Die();
        }
        
    }
    public void Die()
    {
        gameObject.SetActive(false);
    }
    public void SetHealth(int health)
    {
        currentHealth = health;
    }
}
