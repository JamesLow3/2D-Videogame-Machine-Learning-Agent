using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using Unity.VisualScripting;
using System;
using System.Linq;
public class PlayerAgentIzz : Agent // Note that BirdAgent implements 'Agent', not 'MonoBehaviour'
{
    public float speedMultiplier;
    public EnemySpawner enemySpawner;
    private Vector2 startingPos;
    // Store a reference to the Rigidbody2D component required to use 2D Physics.
    private Rigidbody2D rb2d;
    private SpriteRenderer sr;
    public Health healthHandler;
    public LevelUp levelHandler;
    public PlayerAttack attackHandler;
    public GameObject attackPoint;
    public PickupManager pickupHandler;
    public GameObject topBarrier;
    public GameObject rightBarrier;
    public GameObject leftBarrier;
    public GameObject bottomBarrier;
    private int curr_eps = 0;

    void Start()
    {
        // TODO: Allows training to run in the background when the Unity window loses focus.
        Application.runInBackground = true;
        // Get and store a references to the Rigidbody2D and SpriteRenderer components.
        rb2d = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        startingPos = transform.position;
        healthHandler = GetComponent<Health>();
        levelHandler = GetComponent<LevelUp>();
        attackHandler = GetComponent<PlayerAttack>();
        pickupHandler = FindFirstObjectByType<PickupManager>();

    }
    public override void OnEpisodeBegin()
    {
        // Reset the game
        curr_eps += 1;
        Debug.Log("Episode" + curr_eps);
        transform.position = startingPos;
        rb2d.linearVelocity = Vector2.zero;
        healthHandler.ResetHealth();
        levelHandler.ResetLevel();
        enemySpawner.ResetEnemies();
        attackHandler.ResetAttack();
        pickupHandler.ResetPickups();
    }
    public override void CollectObservations(VectorSensor sensor)
    {
        // Give player position
        sensor.AddObservation(transform.position);

        // Give player direction
        if (sr.flipX == true)
        {
            sensor.AddObservation(1.0f);
        }
        else
        {
            sensor.AddObservation(0.0f);
        }

        // Give health info
        sensor.AddObservation(healthHandler.maxHealth);
        sensor.AddObservation(healthHandler.currentHealth);

        // Give level info
        sensor.AddObservation(levelHandler.currentLevel);
        sensor.AddObservation((float)levelHandler.currentXP);

        // Give attack info
        sensor.AddObservation(attackHandler.attackRange);
        sensor.AddObservation(attackHandler.attackDamage);
        //sensor.AddObservation(attackHandler.isCoolingDown);

        // Give enemy distance
        List<GameObject> nearestEnemies = FindNearestThree("Enemy");

        // Always add 3 sets of observations, even if there are less than 3 enemies
        for (int i = 0; i < 3; i++)
        {
            if (i < nearestEnemies.Count && nearestEnemies[i] != null)
            {
                GameObject enemy = nearestEnemies[i];

                // Distance
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                sensor.AddObservation(distance);

                // Direction (1 = right, 0 = left, 0.5 = same x)
                if (enemy.transform.position.x < transform.position.x)
                {
                    sensor.AddObservation(0.0f);
                }
                else if (enemy.transform.position.x > transform.position.x)
                {
                    sensor.AddObservation(1.0f);
                }
                else
                {
                    sensor.AddObservation(0.5f);
                }

                // Y-axis difference check
                float yDiff = Mathf.Abs(transform.position.y - enemy.transform.position.y);
                sensor.AddObservation(yDiff < 1.0f ? 1.0f : 0.0f);
            }
            else
            {
                // Pad with zeros if fewer than 3 enemies
                sensor.AddObservation(0.0f); // distance
                sensor.AddObservation(0.0f); // direction
                sensor.AddObservation(0.0f); // y-diff check
            }
        }

        // Give health pickup distance
        GameObject nearestHealthPickup = FindNearest("HealthPickup");

        if (nearestHealthPickup != null)
        {
            float distance = Vector2.Distance(transform.position, nearestHealthPickup.transform.position);
            sensor.AddObservation(distance);
        }
        else
        {
            sensor.AddObservation(0.0f);
        }

        // Give xp pickup distance
        GameObject nearestXpPickup = FindNearest("XpPickup");

        if (nearestXpPickup != null)
        {
            float distance = Vector2.Distance(transform.position, nearestXpPickup.transform.position);
            sensor.AddObservation(distance);
        }
        else
        {
            sensor.AddObservation(0.0f);
        }

        // Give barrier information
        float topDist = Vector2.Distance(transform.position, topBarrier.transform.position);
        float rightDist = Vector2.Distance(transform.position, rightBarrier.transform.position);
        float leftDist = Vector2.Distance(transform.position, leftBarrier.transform.position);
        float bottomDist = Vector2.Distance(transform.position, bottomBarrier.transform.position);

        sensor.AddObservation(topDist);
        sensor.AddObservation(rightDist);
        sensor.AddObservation(leftDist);
        sensor.AddObservation(bottomDist);


    }
    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        // Reward for surviving
        AddReward(0.001f);

        // Branch 0 - Movement actions
        int movementAction = actionBuffers.DiscreteActions[0];
        float moveHorizontal = 0.0f;
        float moveVertical = 0.0f;
        switch (movementAction)
        {
            case 0: // Don't move
                break;
            case 1:
                moveHorizontal = -1.0f;
                break;
            case 2:
                moveVertical = 1.0f;
                break;
            case 3:
                moveHorizontal = 1.0f;
                break;
            case 4:
                moveVertical = -1.0f;
                break;
        }

        // Flip the bird to face the horizontal direction chosen.
        if (moveHorizontal < 0)
        {
            sr.flipX = true;
            attackPoint.transform.localPosition = new Vector2(-0.494f, 0.035f);
        }
        else if (moveHorizontal > 0)
        {
            sr.flipX = false;
            attackPoint.transform.localPosition = new Vector2(0.416f, 0.035f);
        }

        // Make the agent move
        Vector2 forceDirection = new Vector2(moveHorizontal, moveVertical);
        rb2d.AddForce(forceDirection * speedMultiplier);

        // Branch 0 end

        // Branch 1 - Upgrade actions
        int upgradeAction = actionBuffers.DiscreteActions[1];
        if (levelHandler.canLevelUp == true)
        {
            switch (upgradeAction)
            {
                case 0: // Upgrade health
                    Debug.Log("Health boost");
                    levelHandler.OnPowerUpChoice("Health Boost");
                    break;
                case 1: // Upgrade attack damage
                    Debug.Log("attack boost");
                    levelHandler.OnPowerUpChoice("Attack Boost");
                    break;
                case 2: // Upgrade attack range
                    Debug.Log("range boost");
                    levelHandler.OnPowerUpChoice("Range Boost");
                    break;
            }
        }

        // Branch 1 end

        // Branch 2 - Ultimate move action
        int ultimateAction = actionBuffers.DiscreteActions[2];
        if (attackHandler.isCoolingDown == false)
        {
            switch (ultimateAction)
            {
                case 0: // Use ultimate move
                    attackHandler.UltAttack();
                    attackHandler.StartCooldown();
                    break;
                case 1: // Dont use ultimate move
                    break;
            }

        }

        // Branch 2 end

    }

    GameObject FindNearest(string tag)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(tag);
        GameObject nearest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject e in enemies)
        {
            float dist = Vector2.Distance(transform.position, e.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = e;
            }
        }

        return nearest;
    }

    List<GameObject> FindNearestThree(string tag)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(tag);
        List<GameObject> nearestThree = new List<GameObject>();

        // Sort all enemies by distance
        var sortedEnemies = enemies
            .OrderBy(e => Vector2.Distance(transform.position, e.transform.position))
            .Take(3); // Take the 3 closest

        // Add them to the list
        nearestThree.AddRange(sortedEnemies);

        return nearestThree;
    }

    // Reward for hitting an enemy
    public void HitEnemyReward()
    {
        //Debug.Log("Hit enemy reward");
        AddReward(0.5f);
    }

    // Penalty for taking damage
    public void TakingDamagePenalty()
    {
        //Debug.Log("Take damage penalty");
        AddReward(-0.25f);
    }

    // Reward for picking up pickups
    public void PickupsReward()
    {
        //Debug.Log("Pickup reward");
        AddReward(0.25f);
    }

    // Reward for leveling up
    public void LevelUpReward()
    {
        //Debug.Log("Level up reward");
        AddReward(0.2f);
    }

    // Reward for using ult
    public void UltReward()
    {
        //Debug.Log("Ult reward");
        AddReward(0.2f);
    }

    // Penalty for dying
    public void DiePenalty()
    {
        //Debug.Log("Die penalty");
        AddReward(-1.0f);
    }
}

