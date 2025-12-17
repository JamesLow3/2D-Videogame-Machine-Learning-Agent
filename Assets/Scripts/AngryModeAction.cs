// Used for the GOAP, where Angry Mode is where random obstacles like Fire is spawned in random places around the Map
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class AngryModeAction : GOAPAction
{
    public GameObject player;

    // The Obstacle Prefab spawned when Boss is Angry
    public GameObject obstacleSpawned;
    // Helps define where the Fire would be spawned
    public GameObject background;

    // Parent Category
    public GameObject obstacleSpawnedCategory;

    public int numberOfObstaclesSpawned = 10;

    public float obstacleAliveFor = 5.0f;


    private GameObject agent;

    private bool isDone = false;

    private bool hasSpawned = false;

    public AudioSource angryModeSound;


    // Keeps track of the Locations that the Obstacle has spawned in
    private List<Vector3> obstacleLocations = new List<Vector3>();

    void Start()
    {
        // Define the Preconditions and the changes that occur because of the Action
        preconditions = new Dictionary<string, bool> { { "isHealthLow", true }, { "isInAngryMode", false }, { "isSafe", true } };
        effects = new Dictionary<string, bool> { { "isInAngryMode", true } };

        GameObject existing = GameObject.Find("ObstacleSpawnedCategory");
        if (existing != null)
        {
            obstacleSpawnedCategory = existing;
        }
        else
        {
            obstacleSpawnedCategory = new GameObject("ObstacleSpawnedCategory");
        }
    }


    public override bool CheckProceduralPrecondition(GameObject agent)
    {
        player = GameObject.FindWithTag("Player");
        this.agent = agent;

        Debug.Log("AngryModeAction: Check Procedural Precondition for Angry Mode Action");
        return player != null;
    }

    public override bool Perform(GameObject agent)
    {
        this.agent = agent;


        if (hasSpawned)
            return true;

        Debug.Log("AngryModeAction: Currently spawning obstacles");

        Renderer[] tileRenderers = background.GetComponentsInChildren<Renderer>();

        // Combine all of the Bounds of the Child Tile Objects that form the Background into a combined one
        Bounds combinedBounds = tileRenderers[0].bounds;

        foreach (Renderer r in tileRenderers)
        {
            combinedBounds.Encapsulate(r.bounds);
        }

        // Ensure that the Locations of the Obstacles stored is empty before we spawn the obstacles
        obstacleLocations.Clear();

        // Spawn the Obstacles randomly around the Map
        for (int k = 0; k < numberOfObstaclesSpawned; k++)
        {
            float x = Random.Range(combinedBounds.min.x, combinedBounds.max.x);
            float y = Random.Range(combinedBounds.min.y, combinedBounds.max.y);
            Vector3 spawnPos = new Vector3(x, y, 0f);

            // Check if the Spawn Position already exists to prevent Obstacle from spawning near existing obstacles
            if (obstacleLocationChecker(spawnPos))
            {
                obstacleLocations.Add(spawnPos);

                GameObject newObstacle = Instantiate(obstacleSpawned, spawnPos, Quaternion.identity, obstacleSpawnedCategory.transform);

                Destroy(newObstacle, obstacleAliveFor);
            }
            obstacleLocations.Add(spawnPos);
        }

        isDone = true;
        hasSpawned = true;

        angryModeSound.Play();

        GOAPAgent goapAgent = agent.GetComponent<GOAPAgent>();
        goapAgent.SetIsInAngryMode(true);

        return true;
    }

    public override bool IsDone()
    {
        // Check if there is obstacles spawned
        return isDone;
    }

    public override void ResetAction()
    {
        isDone = false;
        hasSpawned = false;
    }

    private bool obstacleLocationChecker(Vector3 spawnPos)
    {
        bool status = true;

        foreach (var location in obstacleLocations)
        {
            if (Vector3.Distance(location, spawnPos) <= 2.0f)
            {
                status = false;
                break;
            }
        }

        return status;
    }
    
    public void RemoveObstacles()
    {
        foreach (Transform child in obstacleSpawnedCategory.transform)
        {
            Destroy(child.gameObject);
        }

        Debug.Log("AngryModeAction: All obstacles removed because boss died.");
    }
    

}