using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using JamesMLAgents;
namespace JamesMLAgents
{
    public class Enemy : MonoBehaviour
    {

        public Transform player;
        public float moveSpeed = 1.0f;
        private Animator anim;
        private SpriteRenderer spriteRenderer;
        public float damageInflicted = 5f;
        public float damageCooldown = 0.8f;
        private float damageTimer = 0.0f;

        void Start()
        {
            anim = gameObject.GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            GameObject playerObj = GameObject.FindWithTag("Player");

            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        void Update()
        {
            // Make enemy go to player
            if (player != null)
            {
                Vector2 direction = (player.position - transform.position).normalized;
                transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);

                // Flip sprite according to player's position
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

        // Reduce player hp if collides with enemy
        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && damageTimer <= 0f)
            {
                anim.SetBool("hit", true);
                collision.gameObject.GetComponent<Health>().TakeDamage(damageInflicted, transform.position);
                damageTimer = damageCooldown;
            }

        }

        // Used for exiting attack animation
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                anim.SetBool("hit", false);
            }
        }
    }

}