using System.Collections;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using System;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{

    public GameObject EnemyPrefab;
    public GameObject BossPrefab;
    public float spawnTimer = 0.0f;
    public float spawnInterval = 5.0f;
    public float waveSize = 2.0f;
    public float healthMult = 1.0f;
    public float enemiesSpawnedCount = 0.0f;
    public float maxWave = 5.0f;
    public float currWave = 0.0f;
    public List<GameObject> activeEnemies = new List<GameObject>();
    private bool hasSpawnedBoss = false;

    public GameObject waveNumberText;

    public GameObject currentWaveText;

    public GameObject waveCompletedIndicator;

    public AudioSource waveCompletedSound;

    void Start()
    {
        BossSettings.BossDifficulty currentDifficulty = BossSettings.bossDifficulty;
        Debug.Log("Boss difficulty is: " + currentDifficulty);

        if (currentDifficulty == BossSettings.BossDifficulty.Easy)
        {
            BossPrefab = Resources.Load<GameObject>("EasyBossPrefab");
        }
        else if (currentDifficulty == BossSettings.BossDifficulty.Hard)
        {
            BossPrefab = Resources.Load<GameObject>("BossPrefab");
        }
        else
        {
            Debug.Log("EnemySpawner: Boss Difficulty Not Set");
        }

        if (BossPrefab == null)
        {
            Debug.Log("EnemySpawner: Boss prefab could not be found");
        }
    }

    void Update()
    {

        spawnTimer += Time.deltaTime;

        // Spawn enemy every x seconds
        if (spawnTimer > spawnInterval)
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

                StartCoroutine(WaveIndicator());
            }

            if (currWave == maxWave && hasSpawnedBoss == false)
            {
                GameObject boss = Instantiate(BossPrefab, randSpawnPoint(), transform.rotation);
                activeEnemies.Add(boss);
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

    // Function to reset enemies for new episode
    public void ResetEnemies()
    {
        spawnTimer = 0.0f;
        spawnInterval = 5.0f;
        waveSize = 2.0f;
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
    } 

    
    private IEnumerator WaveIndicator()
    {
        // Display the gameobjects
        waveCompletedIndicator.SetActive(true);
        waveNumberText.SetActive(true);
        waveNumberText.GetComponent<TextMeshProUGUI>().text = $"Start Wave {currWave + 1}";
        currentWaveText.GetComponent<TextMeshProUGUI>().text = $"Current Wave: {currWave + 1}";
        waveCompletedSound.Play();
        yield return new WaitForSeconds(3f);

        // Hide the indicators
        waveCompletedIndicator.SetActive(false);
        waveNumberText.SetActive(false);
    }
}
