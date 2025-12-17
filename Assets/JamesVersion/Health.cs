using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace JamesMLAgents
{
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
        public PlayerAgent playerAgent;
        public GameObject player;
        public int xpCount = 2;
        public float spawnRadius = 1.5f;

        void Start()
        {
            rb = gameObject.GetComponent<Rigidbody2D>();
            player = GameObject.FindWithTag("Player");

            currentHealth = maxHealth;
        }

        public void TakeDamage(float damage, Vector2 sourcePosition)
        {
            // ouchVoice.Play();
            if (CompareTag("Player"))
            {
                playerAgent = player.GetComponent<PlayerAgent>();
                playerAgent.HandleTakeDamage();
            }
            else if (CompareTag("Enemy"))
            {
                playerAgent = player.GetComponent<PlayerAgent>();
                playerAgent.HandleHitEnemy();
            }
            currentHealth -= damage;
            //Debug.Log($"Health: The Health of {this} is now {currentHealth}");

            //Debug.Log("Here");
            UpdateHealthBar();
            StartCoroutine(Knockback(sourcePosition));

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
                    playerAgent = player.GetComponent<PlayerAgent>();
                    playerAgent.HandleKillEnemy();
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
                if (gameObject != null)
                {
                    Destroy(gameObject);
                }
            }
            else if (CompareTag("Boss"))
            {
                playerAgent = player.GetComponent<PlayerAgent>();
                playerAgent.HandleKillBoss();
                Time.timeScale = 0.0f;
            }

            // Destroy the GameObject
            // if (gameObject != null)
            // {
            //     Destroy(gameObject);
            // }

            // If player dies, stop the game
            if (CompareTag("Player"))
            {
                // playerAgent.HandlePlayerDeath();
                // Time.timeScale = 0.0f;
                // SceneManager.LoadScene("EndScreen");
                // playerAgent.HandlePlayerDeath();
                Debug.Log("Episode ended");
                playerAgent.EndEpisode();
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
        public void ResetHealth()
        {
            currentHealth = 20;
            maxHealth = 20;
        }
    }
}