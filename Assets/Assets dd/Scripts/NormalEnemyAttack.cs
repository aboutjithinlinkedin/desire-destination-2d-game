using UnityEngine;
using Unity.Cinemachine;

public class NormalEnemyAttack : MonoBehaviour
{
    public int damage = 5;
    public CinemachineImpulseSource impulseSource;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.NormalEnemyDamage(damage);

                if (impulseSource != null)
                {
                    impulseSource.GenerateImpulse();
                }
            }
        }
    }
}
