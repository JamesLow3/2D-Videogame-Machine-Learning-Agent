using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using System.Collections.Generic;
namespace JamesMLAgents
{
    public class PlayerAgent : Agent
    {
        private Rigidbody2D rb2d;
        private SpriteRenderer sr;
        public float speedMultiplier;
        public EnemySpawner enemySpawner;
        public GameObject player;
        public int curr_eps;
        private Vector3 initialPosition;
        public Enemy enemy;
        public XP xp;
        public PickupManager PickupManager;
        public HealthPickup healthPickup;
        public LevelUp levelUpScript;
        public Health health;
        public PlayerAttack playerAttack;
        private bool waitingForPowerUpChoice = false;
        // public float wallDetectDistance = 10.0f;
        public GameObject topWall;
        public GameObject rightWall;
        public GameObject leftWall;
        public GameObject bottomWall;
        public LayerMask wallLayerMask;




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
            curr_eps += 1;
            Debug.Log($"Episode {curr_eps} started with MaxStep = {MaxStep}");
            transform.position = initialPosition;
            rb2d.linearVelocity = Vector2.zero;
            health.ResetHealth();
            levelUpScript.ResetLevel();
            enemySpawner.ResetEnemies();
            playerAttack.ResetAttack();
            PickupManager.ResetPickups();
            Time.timeScale = speedMultiplier;
            RectTransform barTransform = health.healthbarFill.GetComponent<RectTransform>();
            Vector2 size = barTransform.sizeDelta;
            size.x = 3;
            barTransform.sizeDelta = size;
            health.UpdateHealthBar();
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
            sensor.AddObservation((float)levelUpScript.currentXP);
            sensor.AddObservation(playerAttack.attackDamage);
            sensor.AddObservation(playerAttack.attackRange);
            sensor.AddObservation(health.currentHealth);
            sensor.AddObservation(health.maxHealth);

            float topDist = Vector2.Distance(transform.position, topWall.transform.position);
            float rightDist = Vector2.Distance(transform.position, rightWall.transform.position);
            float leftDist = Vector2.Distance(transform.position, leftWall.transform.position);
            float bottomDist = Vector2.Distance(transform.position, bottomWall.transform.position);

            sensor.AddObservation(topDist);
            sensor.AddObservation(rightDist);
            sensor.AddObservation(leftDist);
            sensor.AddObservation(bottomDist);

            // Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

            // foreach (Vector2 dir in directions)
            // {
            //     RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, 1f, wallLayerMask);
            //     sensor.AddObservation(hit.collider != null && hit.collider.CompareTag("Wall") ? 1.0f : 0.0f);
            // }

            //Debug.Log("Wallcount: " + wallCount);


            if (sr.flipX == true)
            {
                sensor.AddObservation(1.0f);
            }
            else
            {
                sensor.AddObservation(0.0f);
            }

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
            //Debug.Log("Timescale: " + Time.timeScale);
            //Debug.Log("enemy count" + enemyCount);
        }

        public override void OnActionReceived(ActionBuffers actionBuffers)
        {
            // Small reward for surviving
            AddReward(0.001f);

            // Small continuous penalty for hugging walls
            Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
            float checkDistance = 2.0f;

            foreach (Vector2 dir in directions)
            {
                RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, checkDistance, wallLayerMask);
                Debug.DrawRay(transform.position, dir * checkDistance, Color.red, 0.1f);

                if (hit.collider != null)
                {
                    // Debug.Log("Ray hit: " + hit.collider.name);
                    if (hit.collider.CompareTag("Wall"))
                    {
                        Debug.Log("Adding negative reward for wall proximity");
                        AddReward(-0.0001f);
                    }
                }
            }


            // Branch 0: Movement Choice

            int movementAction = actionBuffers.DiscreteActions[0];
            float moveHorizontal = 0.0f;
            float moveVertical = 0.0f;
            switch (movementAction)
            {
                case 0:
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

            if (moveHorizontal < 0)
            {
                sr.flipX = true;
            }
            else if (moveHorizontal > 0)
            {
                sr.flipX = false;
            }

            Vector2 forceDirection = new Vector2(moveHorizontal, moveVertical);
            rb2d.AddForce(forceDirection);

            // Debug.Log("Is cooling down?: " + playerAttack.isCoolingDown);
            // Branch 1 - Ultimate move action
            int ultimateAction = actionBuffers.DiscreteActions[1];
            if (playerAttack.isCoolingDown == false)
            {
                switch (ultimateAction)
                {
                    case 0: // Use ultimate move
                        Debug.Log("Using ultimate move");
                        playerAttack.UltAttack();
                        playerAttack.StartCooldown();
                        break;
                    case 1: // Dont use ultimate move
                        break;
                }
            }

            // Branch 2: Upgrade Choice

            int upgradeAction = actionBuffers.DiscreteActions[2];
            if (waitingForPowerUpChoice)
            {
                AddReward(-0.001f);
                switch (upgradeAction)
                {
                    case 0: // Upgrade health
                        levelUpScript.OnPowerUpChoice("Health Boost");
                        waitingForPowerUpChoice = false;
                        break;
                    case 1: // Upgrade attack damage
                        levelUpScript.OnPowerUpChoice("Attack Boost");
                        waitingForPowerUpChoice = false;
                        break;
                    case 2: // Upgrade attack range
                        levelUpScript.OnPowerUpChoice("Range Boost");
                        waitingForPowerUpChoice = false;
                        break;
                }
            }
        }

        // Additional Helper Methods
        public void StartPowerUpChoice()
        {
            Debug.Log("Starting Power Up Choice");
            waitingForPowerUpChoice = true;
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Wall"))
            {
                Debug.Log("Collided with wall!");
                AddReward(-0.01f);
            }
        }

        // Reward Handlers

        public void HandleKillEnemy()
        {
            AddReward(0.50f);
            Debug.Log("Enemy Defeated!");
        }
        public void HandleHitEnemy()
        {
            AddReward(0.1f);
            Debug.Log("Enemy Defeated!");
        }
        public void HandlePickPowerup()
        {
            AddReward(0.3f);
            Debug.Log("Powerup Chosen!");
        }
        public void HandleKillBoss()
        {
            AddReward(1.0f);
            Debug.Log("Boss Defeated!");
            EndEpisode();
        }
        public void HandleGetXP()
        {
            AddReward(0.1f);
        }
        public void HandleTakeDamage()
        {
            AddReward(-0.3f);
            Debug.Log("Enemy Defeated!");
        }
        public void HandleUltMulti(float reward)
        {
            AddReward(reward);
            Debug.Log("Multi ult hits!");
        }
    }
}