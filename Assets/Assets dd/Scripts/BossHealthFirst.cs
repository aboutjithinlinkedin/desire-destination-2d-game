using UnityEngine;

public class BossHealthFirst : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public EnemyBarHealth enemyBarHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        enemyBarHealth.SetMaxHealth(maxHealth);
    }

    private void Update()
    {
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        enemyBarHealth.SetHealth(currentHealth);
    }
}
