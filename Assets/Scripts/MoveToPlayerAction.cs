// Defines the types of Actions that the Boss can take

using System.Collections.Generic;
using UnityEngine;

public class MoveToPlayerAction : GOAPAction
{
    public GameObject player;
    private GameObject agent;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // Define the Preconditions and the changes that occur because of the Action
        preconditions = new Dictionary<string, bool> { { "isPlayerInRange", false } };
        effects = new Dictionary<string, bool> { { "isPlayerInRange", true } };

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Checks the conditions before action is done
    public override bool CheckProceduralPrecondition(GameObject agent)
    {
        player = GameObject.FindWithTag("Player");
        this.agent = agent;
        return player != null && Vector3.Distance(agent.transform.position, player.transform.position) > 1.0f;
    }

    public override bool Perform(GameObject agent)
    {
        this.agent = agent;

        Debug.Log("BossActions: Currently moving towards Player");
        agent.transform.position = Vector3.MoveTowards(agent.transform.position, player.transform.position, Time.deltaTime * 3f);

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = player.transform.position.x > transform.position.x;
        }

        if ((agent.GetComponent<GOAPAgent>().getAgentHealth() <= agent.GetComponent<GOAPAgent>().agentLowHealth) && !IsDone())
        {
            Debug.Log("BossActions: Aborting move to player, health low");
            return true;
        }

        GOAPAgent goapAgent = agent.GetComponent<GOAPAgent>();
        // Debug.Log($"MoveToPlayerAction: heart is {goapAgent.IsInAngryMode()}");
        if (goapAgent.IsInAngryMode())
        {
            Debug.Log("MoveToPlayerAction: Boss is finishing angry mode");
            goapAgent.SetIsInAngryMode(false);
        }

        // Debug.Log("BossActions: Distance from Agent to Player " + Vector3.Distance(agent.transform.position, player.transform.position));
        return false;
    }

    public override bool IsDone()
    {
        // if (agent == null || player == null)
        // {
        //     Debug.LogError("BossActions: Agent or Player still missing");
        //     return false;
        // }

        // Checks if the Boss is at the Player Position
        return Vector3.Distance(agent.transform.position, player.transform.position) < 1.0f;
    }
}


