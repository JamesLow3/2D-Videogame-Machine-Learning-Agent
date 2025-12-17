using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using UnityEngine.UI;

public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 0.5f;

    // Gets the Enemy Layer
    public LayerMask enemyLayer;

    public AudioSource attackSound;

    public AudioSource swooshSound;

    // The position of where the attack is done
    public Transform attackPoint;

    public Transform _player;

    public float attackDamage = 10f;

    public float attackCooldown = 0.5f;

    // Keeps track of when the player can attack next
    private float nextAttackTime = 0f;

    private Animator anim;

    public Image cooldownImage;
    public float cooldownDuration = 30f;
    public float cooldownRemaining;
    public bool isCoolingDown = true;
    public PlayerAgentIzz playerAgent;
    SpriteRenderer sr;

    void Start()
    {
        playerAgent = FindFirstObjectByType<PlayerAgentIzz>();
        anim = gameObject.GetComponent<Animator>();
        sr = gameObject.GetComponent<SpriteRenderer>();
    }
    void FixedUpdate()
    {

        if (Time.time >= nextAttackTime)
        {
            Attack();
            // Update the Attack Cooldown
            nextAttackTime = Time.time + attackCooldown;
        }
    }
    void Update()
    {
        if (isCoolingDown)
        {
            cooldownRemaining -= Time.deltaTime;
            cooldownImage.fillAmount = 1f - (cooldownRemaining / cooldownDuration);

            if (cooldownRemaining <= 0f)
            {

                isCoolingDown = false;
                cooldownImage.fillAmount = 0f;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            //Debug.Log("Pressed space!");
            if (!isCoolingDown)
            {
                //Debug.Log("Attack with ultimate!");
                UltAttack();
                StartCooldown();
            }
        }


    }

    private void Attack()
    {

        float direction = sr.flipX ? -1f : 1f; // -1 if flipped, 1 if not
        attackPoint.localPosition = new Vector3(0.8f * direction, attackPoint.localPosition.y, attackPoint.localPosition.z);

        // Create a Circular Area around the Player, which checks for the Enemy Colliders
        Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        if (enemiesHit.Length >= 1)
        {
            attackSound.Play();
            anim.SetBool("isAttacking", true);
            foreach (Collider2D enemy in enemiesHit)
            {
                // Calll the Enemies Take Damage
                SpriteRenderer enemySr = enemy.GetComponent<SpriteRenderer>();
                enemySr.color = Color.red;
                StartCoroutine(ResetColorAfterDelay(enemySr, 0.2f));
                enemy.GetComponent<Health>().TakeDamage(attackDamage, enemy.transform.position);
                if (playerAgent != null)
                {
                    playerAgent.HitEnemyReward();
                }
            }
        }
        else
        {
            anim.SetBool("isAttacking", false);
            // // Play Swoosh Sound if Player attacking nothing
            // swooshSound.Play();
        }
    }

    public void UltAttack()
    {
        Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(_player.position, attackRange * 2, enemyLayer);

        if (enemiesHit.Length >= 1)
        {
            attackSound.Play();
            anim.SetBool("isAttacking", true);
            foreach (Collider2D enemy in enemiesHit)
            {
                // Calll the Enemies Take Damage
                SpriteRenderer enemySr = enemy.GetComponent<SpriteRenderer>();
                enemySr.color = Color.red;
                StartCoroutine(ResetColorAfterDelay(enemySr, 0.2f));
                enemy.GetComponent<Health>().TakeDamage((attackDamage * 2), enemy.transform.position);
                // Reward agent for attacking
                if (playerAgent != null)
                {
                    playerAgent.HitEnemyReward();
                }
            }
            if (playerAgent != null)
            {
                playerAgent.UltReward();
            }
        }
        else
        {
            anim.SetBool("isAttacking", false);
            // // Play Swoosh Sound if Player attacking nothing
            // swooshSound.Play();
        }
    }

    // For Debugging
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
        {
            return;
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    private IEnumerator ResetColorAfterDelay(SpriteRenderer sr, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (sr != null)
        {
            sr.color = Color.white;
        }
    }
    public void StartCooldown()
    {
        cooldownRemaining = cooldownDuration;
        isCoolingDown = true;
        cooldownImage.fillAmount = 1f;
    }

    // Reset attack stats for each episode
    public void ResetAttack()
    {
        attackRange = 0.5f;
        attackDamage = 10f;
        attackCooldown = 0.5f;
        nextAttackTime = 0f;
    }
}