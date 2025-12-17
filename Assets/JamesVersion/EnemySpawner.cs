using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using System;
using System.Collections.Generic;

namespace JamesMLAgents
{
    public class EnemySpawner : MonoBehaviour
    {

        public GameObject EnemyPrefab;
        public GameObject BossPrefab;
        public float spawnTimer = 0.0f;
        public float spawnInterval = 10.0f;
        public float waveSize = 3.0f;
        public float healthMult = 1.0f;
        public float enemiesSpawnedCount = 0.0f;
        public float maxWave = 5.0f;
        public float currWave = 0.0f;
        public List<GameObject> activeEnemies = new List<GameObject>();
        private bool hasSpawnedBoss = false;
        public PlayerAgent playerAgent;
        public GameObject player;
        public GameObject boss;

        void Start()
        {

        }

        void Update()
        {

            // if (hasSpawnedBoss == false)
            // {
            //     Instantiate(BossPrefab, randSpawnPoint(), transform.rotation);
            //     hasSpawnedBoss = true;
            // }

            spawnTimer += Time.deltaTime;

            // Spawn enemy every x seconds
            if (spawnTimer > 10.0f)
            {
                spawnTimer = 0.0f;
                GameObject enemy = Instantiate(EnemyPrefab, randSpawnPoint(), transform.rotation);
                activeEnemies.Add(enemy);
                enemiesSpawnedCount += 1;
                //Debug.Log("enemies spawned");

                // If each wave has passed, increase enemy base hp and reduce spawn timer
                if (enemiesSpawnedCount % waveSize == 0 && enemiesSpawnedCount != 0 && currWave < maxWave)
                {
                    //Debug.Log("Upgraded enemies");
                    //Debug.Log("Enemies spawned: " + enemiesSpawnedCount);
                    healthMult += 0.5f;
                    spawnInterval -= 0.2f;
                    currWave += 1;

                    playerAgent = player.GetComponent<PlayerAgent>();
                    // playerAgent.HandleBeatWave();
                }

                if (currWave == maxWave && hasSpawnedBoss == false)
                {
                    Instantiate(BossPrefab, randSpawnPoint(), transform.rotation);
                    activeEnemies.Add(enemy);
                    hasSpawnedBoss = true;
                }

                // Used for enemy health upgrades
                Health healthScript = enemy.GetComponent<Health>();
                float scaledHealth = 20 * healthMult;
                healthScript.maxHealth = scaledHealth;
                healthScript.currentHealth = scaledHealth;
                //Debug.Log(healthScript.maxHealth);
            }
        }

        // Function to get a random spawn point for enemies
        private Vector2 randSpawnPoint()
        {

            float randomAngle = UnityEngine.Random.Range(-Mathf.PI, Mathf.PI);
            Vector2 randomDirection = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));
            Vector2 randPoint = 20.0f * randomDirection;

            return randPoint;
        }

        public void ResetEnemies()
        {
            spawnTimer = 0.0f;
            spawnInterval = 8.0f;
            waveSize = 3.0f;
            healthMult = 1.0f;
            enemiesSpawnedCount = 0.0f;
            maxWave = 5.0f;
            currWave = 0.0f;
            hasSpawnedBoss = false;

            foreach (GameObject e in activeEnemies)
            {
                if (e != null)
                    Destroy(e.gameObject);
            }
            activeEnemies.Clear();
            boss = GameObject.FindWithTag("Boss");
            Destroy(boss);
        }
    }
}