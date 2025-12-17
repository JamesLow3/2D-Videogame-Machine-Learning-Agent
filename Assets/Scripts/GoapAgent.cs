using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

public class GOAPAgent : MonoBehaviour
{
    public float agentLowHealth = 30f;
    private Queue<GOAPAction> actionQueue;
    private GOAPPlanner planner;
    private List<GOAPAction> avaliableActions;
    private Dictionary<string, bool> worldState;
    private Dictionary<string, bool> goal;

    public float damageInflicted = 5f;
    private float agentHealth;

    private float damageTimer = 0.0f;

    public float damageCooldown = 0.8f;

    private Animator anim;

    private bool agentIsSafe = false;

    private float behaviorCycleTimer = 0f;
    public float behaviorCycleLength = 5f;
    private bool retreatingPhase = false;

    private bool isInAngryMode = false;

    private bool retreatThenAttackCycle = false;

    private bool wasRecentlyHit = false;

    void Start()
    {
        anim = gameObject.GetComponent<Animator>();

        planner = new GOAPPlanner();

        // Get the Actions that the Agent can do, which is attached to the Gameobject
        avaliableActions = GetComponents<GOAPAction>().ToList();
    }

    void Update()
    {
        agentHealth = GetComponent<Health>().currentHealth;
        Debug.Log("GoapAgent: Agent Health is " + agentHealth);

        // Dynamically update the current state and the Goal State
        worldState = GetWorldState();
        goal = GetGoalState();

        if (actionQueue == null || actionQueue.Count == 0)
        {
            worldState = GetWorldState();
            goal = GetGoalState();

            // // Allows Retreat to be performed again
            // agentIsSafe = false;

            Debug.Log("GoapAgent: Building the Plan");

            foreach (var action in avaliableActions)
            {
                action.ResetAction();
            }
            // Build the Plan of Actions to take
            actionQueue = planner.Plan(gameObject, avaliableActions, worldState, goal);

            if (actionQueue == null)
            {
                Debug.LogWarning("GOAPAgent: Failed to build a plan.");
                return;
            }

            Debug.Log("GOAPAgent: Plan built with " + actionQueue.Count + " actions.");
        }

        // Evaluate the Actions
        if (actionQueue != null && actionQueue.Count > 0)
        {
            Debug.Log("GoapAgent: Evaluate the Actions");
            // Get the first in line without removing
            GOAPAction current = actionQueue.Peek();

            if (current.IsDone())
            {
                // When Action completed remove from queue
                Debug.Log("GoapAgent: Action completed");
                actionQueue.Dequeue();

                // if (goal.ContainsKey("isSafe"))
                // {
                //     agentIsSafe = false;
                // }
                // if (goal.ContainsKey("isAngryAttackComplete"))
                // {
                //     angryAttackComplete = false;
                // }
            }
            else
            {
                if (current.Perform(gameObject))
                {
                    Debug.Log("GoapAgent: Action completed (via Perform return)");
                    actionQueue.Dequeue();
                }
            }
        }

        behaviorCycleTimer += Time.deltaTime;
        if (behaviorCycleTimer >= behaviorCycleLength)
        {
            retreatingPhase = !retreatingPhase;
            behaviorCycleTimer = 0f;

            // Reset safety flag every time we enter retreat phase
            // if (retreatingPhase)
            // {
            //     // agentIsSafe = false;
            // }
        }

        if (damageTimer > 0f)
        {
            damageTimer -= Time.deltaTime;
        }
    }


    //Current World Information
    public Dictionary<string, bool> GetWorldState()
    {
        Debug.Log($"WorldState => isHealthLow: {agentHealth <= agentLowHealth}, " +
                $"isPlayerInRange: {Vector3.Distance(transform.position, GameObject.FindWithTag("Player").transform.position) < 1.0f}, " +
                $"isInAngryMode: {isInAngryMode}, " +
                 $"isSafe: {agentIsSafe}, " +
                $"wasRecentlyHit: {wasRecentlyHit}");

        return new Dictionary<string, bool>
        {
            {"isHealthLow", agentHealth <= agentLowHealth},
            {"isPlayerInRange", Vector3.Distance(transform.position, GameObject.FindWithTag("Player").transform.position) < 1.0f},
            {"isSafe", agentIsSafe},
            { "isInAngryMode", isInAngryMode },
            {"wasRecentlyHit", wasRecentlyHit}
        };
    }


    // Determines the Goal 
    Dictionary<string, bool> GetGoalState()
    {
        if (agentHealth <= agentLowHealth)
        {
            if (wasRecentlyHit)
            {
                return new Dictionary<string, bool>
                    {
                        { "wasRecentlyHit", false }
                    };
            }
            else if (!isInAngryMode)
            {

                return new Dictionary<string, bool>
                {
                    { "isInAngryMode", true }
                };
            }
            else
            {
                return new Dictionary<string, bool>
                {
                    { "isPlayerInRange", true }
                };
            }
        }
        else
        {
            return new Dictionary<string, bool>
            {
                { "isPlayerInRange", true }
            };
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

    public void SetIsSafe(bool safe)
    {
        agentIsSafe = safe;
    }

    public float getAgentHealth()
    {
        return agentHealth;
    }

    public void SetIsInAngryMode(bool done)
    {
        isInAngryMode = done;
    }

    public void NotifyHit()
    {
        wasRecentlyHit = true;
    }

    public void ResetHit()
    {
        wasRecentlyHit = false;
    }

    public bool IsInAngryMode()
    {
        return isInAngryMode;
    }
}