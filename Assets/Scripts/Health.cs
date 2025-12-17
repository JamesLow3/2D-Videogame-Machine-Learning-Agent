using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public float maxHealth = 20f;

    public float startHealth = 20f;

    public float currentHealth = 20f;

    // public AudioSource ouchVoice;

    public float knockbackForce = 5f;

    public float knockbackDuration = 0.2f;

    // The Foreground of the Healthbar
    public Image healthbarFill;
    private bool isKnocked = false;

    private Rigidbody2D rb;

    public GameObject xpPrefab;
    public GameObject healthPickupPrefab;
    public PlayerAgentIzz playerAgentIzz;
    public GameObject player;
    public int xpCount = 2;
    public float spawnRadius = 1.5f;

    public AudioSource dieSound;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        playerAgentIzz = FindFirstObjectByType<PlayerAgentIzz>();
        currentHealth = maxHealth;

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            // Only play the Die Sound for Boss
            if (gameObject.name.Contains("Boss"))
            {
                dieSound = canvas.GetComponent<AudioSource>();
            }
        }
    }

    public void TakeDamage(float damage, Vector2 sourcePosition)
    {
        // ouchVoice.Play();

        currentHealth -= damage;
        //Debug.Log($"Health: The Health of {this} is now {currentHealth}");

        //Debug.Log("Here");
        UpdateHealthBar();
        StartCoroutine(Knockback(sourcePosition));

        GOAPAgent agent = GetComponent<GOAPAgent>();
        if (agent != null)
        {
            // Call to emphasise how the Boss has gotten hit
            agent.NotifyHit();
        }


        if (currentHealth <= 0)
        {
            if (gameObject != null)
            {
                Die();
            }
        }
    }


    public void Die()
    {
        // If the object is an enemy, spawn XP 
        if (CompareTag("Enemy"))
        {
            Vector3 deathPosition = transform.position;

            for (int i = 0; i < xpCount; i++)
            {
                Vector3 randomOffset = Random.insideUnitSphere * spawnRadius;
                randomOffset.y = 0;
                Vector3 spawnPosition = deathPosition + randomOffset;

                Instantiate(xpPrefab, spawnPosition, Quaternion.identity);
                //playerAgent = player.GetComponent<PlayerAgent>();
                //playerAgent.HandleKillEnemy();
            }

            int spawnHealth = Random.Range(1, 10);
            //Debug.Log("Spawnhealth rand = " + spawnHealth);
            if (spawnHealth == 3)
            {
                //Debug.Log("Spawning health!");
                Vector3 randomOffset = Random.insideUnitSphere * spawnRadius;
                randomOffset.y = 0;
                Vector3 spawnPosition = deathPosition + randomOffset;

                Instantiate(healthPickupPrefab, spawnPosition, Quaternion.identity);
            }

            // Play the Die Sound
            if (dieSound != null)
            {
                dieSound.Play();
            }

            // If the Enemy had AngryMode and spawned Obstacles, then remove the Obstaces it had spawned
            if (GetComponent<AngryModeAction>())
            {
                GetComponent<AngryModeAction>().RemoveObstacles();
            }
            // Give reward for killing an enemy
            if (playerAgentIzz != null)
            {
                playerAgentIzz.HitEnemyReward();
            }

            Destroy(gameObject);
        }

        // Destroy the GameObject
        //if (gameObject != null)
        //{
        //Destroy(gameObject);
        //}

        // If player dies, stop the game
        if (CompareTag("Player"))
        {
            if (playerAgentIzz != null)
            {
                playerAgentIzz.DiePenalty();
                Debug.Log("Episode ended");
                playerAgentIzz.EndEpisode();
            }
            else
            {
                Time.timeScale = 0.0f;
                SceneManager.LoadScene("EndScreen");
                Debug.Log("Health: Player Dies");
            }
        }
    }

    private IEnumerator Knockback(Vector2 sourcePosition)
    {
        isKnocked = true;

        Vector2 direction = (rb.position - sourcePosition).normalized;

        // Pause Movement on the Gameobject being knockedback
        rb.linearVelocity = Vector2.zero;

        // Apply the Knockback Force
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);

        // Reset
        rb.linearVelocity = Vector2.zero;
        isKnocked = false;
    }

    public void UpdateHealthBar()
    {
        float fillAmount = currentHealth / maxHealth;
        healthbarFill.fillAmount = fillAmount;
    }

    // Function to reset health for new episode
    public void ResetHealth()
    {
        currentHealth = 20;
        maxHealth = 20;
    }
}