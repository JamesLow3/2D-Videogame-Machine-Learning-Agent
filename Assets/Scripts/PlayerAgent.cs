using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class PlayerAgent : Agent 
{

    private Rigidbody2D rb2d;
    private SpriteRenderer sr;
    public float speedMultiplier;
    public EnemySpawner enemySpawner;
    public GameObject player;

    private Vector3 initialPosition;
    public Enemy enemy;

    public XP xp;
    public PickupManager PickupManager;

    public HealthPickup healthPickup;
    public LevelUp levelUpScript;
    public Health health;

    public PlayerAttack playerAttack;

    private bool waitingForPowerUpChoice = false;
    private int chosenPowerUp = 0;




    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        Application.runInBackground = true;

        initialPosition = transform.position;

        

        levelUpScript = player.gameObject.GetComponent<LevelUp>();

    }

    void Update()
    {
        GameObject enemy = GameObject.Find("Enemy");
    }
    public override void OnEpisodeBegin()
    {
        Debug.Log("Beginning Episode!");

        levelUpScript.currentLevel = levelUpScript.startLevel;
        levelUpScript.requiredXP = levelUpScript.xpPerLevel[0];

        health.currentHealth = health.startHealth;

        transform.position = initialPosition;

        enemySpawner.spawnInterval = 3.0f;
        enemySpawner.waveSize = 10.0f;
        enemySpawner.healthMult = 1.0f;
        enemySpawner.enemiesSpawnedCount = 0.0f;
        enemySpawner.maxWave = 5.0f;
        enemySpawner.currWave = 0.0f;
        playerAttack.cooldownRemaining = 0.0f;
        playerAttack.isCoolingDown = false;
        playerAttack.attackRange = 0.5f;
        playerAttack.attackDamage = 10f;

        PickupManager.ClearXP();
        PickupManager.ClearHealthPickup();
    }


    public override void CollectObservations(VectorSensor sensor)
    {
        // if (sensor == null)
        // {
        //     Debug.LogError("VectorSensor is null in CollectObservations!");
        //     return;
        // }
        // Debug.Log("Transform: " + transform);
        sensor.AddObservation(transform.position.x);
        sensor.AddObservation(transform.position.y);
        sensor.AddObservation(levelUpScript.currentLevel);
        sensor.AddObservation(playerAttack.attackDamage);
        sensor.AddObservation(playerAttack.attackRange);
        sensor.AddObservation(health.currentHealth);
        sensor.AddObservation(health.maxHealth);

        int maxXP = 5;
        int xpCount = 0;

        foreach (XP xp in PickupManager.activeXP)
        {
            if (xp != null && xp.isActiveAndEnabled)
            {
                sensor.AddObservation(xp.transform.position.x - transform.position.x);
                sensor.AddObservation(xp.transform.position.y - transform.position.y);
                xpCount++;
            }
            if (xpCount >= maxXP)
                break;
        }
        for (int i = xpCount; i < maxXP; i++)
        {
            sensor.AddObservation(-1.0f);
            sensor.AddObservation(-1.0f);
        }

        int maxHealthPickup = 5;
        int healthPickupCount = 0;

        foreach (HealthPickup healthPickup in PickupManager.activeHealthPickup)
        {
            if (healthPickup != null && healthPickup.isActiveAndEnabled)
            {
                sensor.AddObservation(healthPickup.transform.position.x - transform.position.x);
                sensor.AddObservation(healthPickup.transform.position.y - transform.position.y);
                healthPickupCount++;
            }
            if (healthPickupCount >= maxHealthPickup)
                break;
        }
        for (int i = healthPickupCount; i < maxHealthPickup; i++)
        {
            sensor.AddObservation(-1.0f);
            sensor.AddObservation(-1.0f);
        }

        int maxEnemies = 5;
        int enemyCount = 0;
        foreach (GameObject enemy in enemySpawner.activeEnemies)
        {
            if (enemy != null)
            {
                sensor.AddObservation(enemy.transform.position.x - transform.position.x);
                sensor.AddObservation(enemy.transform.position.y - transform.position.y);
                enemyCount++;
            }
            if (enemyCount >= maxEnemies)
                break;
        }
        for (int i = enemyCount; i < maxEnemies; i++)
        {
            sensor.AddObservation(-1.0f);
            sensor.AddObservation(-1.0f);
        }
    }

    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        
        int chosenMove = actionBuffers.DiscreteActions[0];

        float moveHorizontal = 0.0f;
        float moveVertical = 0.0f;
        int ultAttackAction = actionBuffers.DiscreteActions[1];
        if (waitingForPowerUpChoice)
        {
            int powerUpChoice = actionBuffers.DiscreteActions[2]; 
            if (powerUpChoice != 0)
            {
                chosenPowerUp = powerUpChoice;
                waitingForPowerUpChoice = false;

                levelUpScript.ApplyPowerUpChoice(chosenPowerUp);

                AddReward(1f);  
            }
            else
            {
                AddReward(-0.01f);
            }
            return;
        }
        switch (chosenMove)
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


        if (moveHorizontal > 0)
        {
            sr.flipX = true;
        }
        else if (moveHorizontal < 0)
        {
            sr.flipX = false;
        }
        Vector2 forceDirection = new Vector2(moveHorizontal, moveVertical);
        rb2d.AddForce(forceDirection * speedMultiplier);
        
        if (ultAttackAction == 1 && playerAttack.isCoolingDown == false)
        {
            playerAttack.UltAttack();
        }
    }

    public void StartPowerUpChoice()
    {
        Debug.Log("Starting Power Up Choice");
        waitingForPowerUpChoice = true;
        chosenPowerUp = 0;
    }
    public void HandleKillEnemy() {
        AddReward(1f);
    }
    public void HandlePickPowerup() {
        AddReward(0.8f);
    }
    public void HandleKillBoss()
    {
        Debug.Log("Game over: Killed Boss");
        AddReward(5f);

    }
    public void HandleGetXP()
    {
        AddReward(0.5f);
    }
    public void HandleGetHealth() {
        AddReward(1f);
    }

    public void HandlePlayerDeath()
    {
        AddReward(-2f);
        Debug.Log("Game over: Player Died");
        EndEpisode();
    }
}
