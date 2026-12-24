using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class PlayerHealth : MonoBehaviour
{
    public GameObject start;
    public GameObject checkPoint;
    public GameObject Player;
    public GameObject checkPoint1;
    public GameObject lavaCheckPoint;
    public GameObject lastCheckPoint;
    public int heart = 3;
    public int maxHealth = 100;
    public int currentHealth;
    public HealthBar healthBar;
    public ShieldBar shieldBar;
    public int currentShield = 0;
    public int maxShield = 200;
    public GameObject gameOver;

    [Header("Game Over Video")]
    public GameObject videoPanel;
    private VideoPlayer videoPlayer;

    public bool checkPointOne = false;
    public bool lava = false;
    public bool last = false;

    [Header("Damage Flash UI")]
    public Image damageOverlay;
    public float flashSpeed = 5f;
    public Color flashColor = new Color(1f, 0f, 0f, 0.5f);
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;

    private bool isFlashing = false;

    private void Start()
    {
        gameOver.SetActive(false);
        if (videoPanel != null)
        {
            videoPlayer = videoPanel.GetComponentInChildren<VideoPlayer>();
            videoPanel.SetActive(false);
        }

        currentShield = 0;
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        shieldBar.SetMaxShield(maxShield);

        if (damageOverlay != null)
            damageOverlay.color = Color.clear;
    }

    private void Update()
    {

        if (heart == 3)
        {
            heart1.SetActive(true);
            heart2.SetActive(true);
            heart3.SetActive(true);
        }
        else if (heart == 2)
        {
            heart1.SetActive(true);
            heart2.SetActive(true);
            heart3.SetActive(false);
        }
        else if (heart == 1)
        {
            heart1.SetActive(true);
            heart2.SetActive(false);
            heart3.SetActive(false);
        }
        if (currentHealth <= 0 && checkPointOne && lava && last)
        {
            Player.transform.position = lastCheckPoint.transform.position;
            Die();
        }
        else if (currentHealth <= 0 && checkPointOne && lava)
        {
            Player.transform.position = lavaCheckPoint.transform.position;
            Die();
        }
        else if (currentHealth <= 0 && checkPointOne && !lava)
        {
            Player.transform.position = checkPoint1.transform.position;
            Die();
        }
        else if (currentHealth <= 0 && !checkPointOne && !lava)
        {
            Player.transform.position = checkPoint.transform.position;
            Die();
        }

        if (Input.GetMouseButtonDown(1) && currentShield >= 25 && currentHealth <= 75)
        {
            currentShield -= 25;
            currentHealth += 25;
            healthBar.SetHealth(currentHealth);
            shieldBar.SetShield(currentShield);
        }

        if (damageOverlay != null && isFlashing)
        {
            damageOverlay.color = Color.Lerp(damageOverlay.color, Color.clear, flashSpeed * Time.deltaTime);
            if (damageOverlay.color.a <= 0.01f)
            {
                damageOverlay.color = Color.clear;
                isFlashing = false;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBar.SetHealth(currentHealth);
        TriggerDamageFlash();
    }

    public void NormalEnemyDamage(int damage)
    {
        currentHealth -= damage;
        healthBar.SetHealth(currentHealth);
        TriggerDamageFlash();
    }

    public void gainShield(int shieldPoints)
    {
        currentShield += shieldPoints;
        shieldBar.SetShield(currentShield);
    }

    private void Die()
    {
        heart -= 1;
        currentHealth = maxHealth;
        healthBar.SetHealth(currentHealth);


        if (heart <= 0)
        {
            Player.SetActive(false);
            gameOver.SetActive(true);

            if (videoPanel != null && videoPlayer != null)
            {
                videoPanel.SetActive(true);
                videoPlayer.isLooping = false;
                videoPlayer.Play();
            }
        }
    }

    private void TriggerDamageFlash()
    {
        if (damageOverlay != null)
        {
            damageOverlay.color = flashColor;
            isFlashing = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("lava"))
        {
            lava = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("checkPoint1"))
        {
            checkPointOne = true;
        }

        if (other.gameObject.CompareTag("lava"))
        {
            lava = true;
        }

        if (other.gameObject.CompareTag("lastCheckP"))
        {
            last = true;
        }
    }
}