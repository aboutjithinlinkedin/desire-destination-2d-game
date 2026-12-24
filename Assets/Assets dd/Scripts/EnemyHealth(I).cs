using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public int ShieldPoint = 50;

    public EnemyBarHealth enemyBarHealth; // Reference to health bar script

    private void Start()
    {
        currentHealth = maxHealth;

        if (enemyBarHealth != null)
        {
            enemyBarHealth.SetMaxHealth(maxHealth);
        }
        else
        {
            Debug.LogWarning("EnemyBarHealth reference is missing on " + gameObject.name);
        }
    }

    void Update()
    {
        if (currentHealth <= 0)
        {
            Debug.Log("Enemy is dead");

            // Give shield to player
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
                if (playerHealth != null && playerHealth.currentShield <= 150)
                {
                    playerHealth.gainShield(ShieldPoint);
                }
            }

            Destroy(gameObject);
        }
    }

    public void TakeDamage(int attackDamage)
    {
        currentHealth -= attackDamage;

        if (enemyBarHealth != null)
        {
            enemyBarHealth.SetHealth(currentHealth);
        }
    }
}
