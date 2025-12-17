using System.Collections.Generic;
using UnityEngine;

public class RetreatFromPlayerAction : GOAPAction
{
    public GameObject player;
    private GameObject agent;
    public float retreatDistance = 3f;

    private bool isDone = false;

    private Vector3 retreatTarget;

    // To prevent the Retreat Target from always recalculating
    private bool targetSet = false;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        preconditions = new Dictionary<string, bool> { { "isHealthLow", true }, { "wasRecentlyHit", true } };

        effects = new Dictionary<string, bool> { { "wasRecentlyHit", false }, { "isSafe", true } };
        
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Checks that the Condition for the action has been met, such as whether the Player exists
    public override bool CheckProceduralPrecondition(GameObject agent)
    {
        this.agent = agent;
        player = GameObject.FindWithTag("Player");
        isDone = false;

        if (player == null)
        {
            return false;
        }


        // The Retreat Distance is calculated
        if (!targetSet)
        {
            Vector3 direction = (agent.transform.position - player.transform.position).normalized;
            retreatTarget = agent.transform.position + direction * retreatDistance;

            // Debug.Log("RetreatFromPlayerAction: Retreat Target is " + retreatTarget);

            targetSet = true;
        }

        return true;
    }

    // Moves the Boss to the Retreat Target away from the Player
    public override bool Perform(GameObject agent)
    {
        this.agent = agent;

        if (!targetSet)
        {
            Vector3 direction = (agent.transform.position - player.transform.position).normalized;
            retreatTarget = agent.transform.position + direction * retreatDistance;

            Debug.Log("RetreatFromPlayerAction: Retreat Target is " + retreatTarget);
            targetSet = true;
        }

        agent.transform.position = Vector3.MoveTowards(agent.transform.position, retreatTarget, Time.deltaTime * 3f);
        Debug.Log("BossActions: Currently retreating from Player");

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = retreatTarget.x > transform.position.x;
        }

        float distance = Vector3.Distance(agent.transform.position, retreatTarget);
        if (distance < 0.5f && !isDone)
        {
            isDone = true;
            agent.GetComponent<GOAPAgent>().ResetHit();
            agent.GetComponent<GOAPAgent>().SetIsSafe(true);
            Debug.Log("RetreatFromPlayerAction: Retreat complete");
        }

        return isDone;
    }

    public override bool IsDone()
    {
        return isDone;
    }

    public override void ResetAction()
    {
        isDone = false;
        targetSet = false;
    }

}