using UnityEngine;
using System.Collections;
using JamesMLAgents;
namespace JamesMLAgents
{
    public class Boss : MonoBehaviour
    {
        public Transform player;
        public float ultCooldown = 8.0f;
        private float ultTimer = 0.0f;
        private Vector2 ultPos = Vector2.zero;
        private bool isUlt = false;
        public float damageInflicted = 8f;

        private Animator anim;
        private SpriteRenderer spriteRenderer;
        private Health bossHealth;
        public float damageCooldown = 0.8f;
        private float damageTimer = 0.0f;

        void Start()
        {

            anim = gameObject.GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            bossHealth = GetComponent<Health>();

            GameObject playerObj = GameObject.FindWithTag("Player");

            if (playerObj != null)
            {
                player = playerObj.transform;
            }

        }

        // Update is called once per frame
        void Update()
        {
            if (player != null)
            {
                ultTimer += Time.deltaTime;

                float currHealth = bossHealth.currentHealth;
                Debug.Log("Current boss health: " + currHealth);

                if (ultTimer > ultCooldown && !isUlt)
                {
                    isUlt = true;
                    ultPos = player.position;
                }

                if (isUlt == true)
                {
                    Vector2 direction = (ultPos - (Vector2)transform.position).normalized;
                    transform.position += (Vector3)(direction * 2.0f * Time.deltaTime);

                    if (Vector2.Distance(transform.position, ultPos) < 2)
                    {
                        isUlt = false;
                        ultTimer = 0.0f;
                    }
                }
                else
                {
                    Vector2 direction = (player.position - transform.position).normalized;
                    transform.position += (Vector3)(direction * 0.5f * Time.deltaTime);
                }

                if (spriteRenderer != null)
                {
                    spriteRenderer.flipX = player.position.x > transform.position.x;
                }
            }

            if (damageTimer > 0f)
            {
                damageTimer -= Time.deltaTime;
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && damageTimer <= 0f)
            {
                anim.SetBool("attack", true);
                collision.gameObject.GetComponent<Health>().TakeDamage(damageInflicted, transform.position);
                damageTimer = damageCooldown;

            }

        }

        // Used for exiting attack animation
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                anim.SetBool("attack", false);
            }
        }
    }
}