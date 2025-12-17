// The Planner that is used for GOAP which is A*

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GOAPPlanner
{
    private class Node
    {
        public Node parentNode;
        public float cost;
        public Dictionary<string, bool> state;

        // The Action taken from the Parent Node to get to the current node
        public GOAPAction action;
    }

    // Checks if the Current State has met the Conditions for the Goal
    private bool isGoalAchieved(Dictionary<string, bool> current, Dictionary<string, bool> goal)
    {
        foreach (var entry in goal)
        {
            // Checks if the Current State has the Condition of Goal and Checks if the Condition Value is same as Goal
            if (!current.ContainsKey(entry.Key) || current[entry.Key] != entry.Value)
            {
                return false;
            }
        }

        return true;
    }


    // Applies the Result or the Effects to the Current State to therefore create a New State
    private Dictionary<string, bool> ApplyEffects(Dictionary<string, bool> current, Dictionary<string, bool> effects)
    {
        var newState = new Dictionary<string, bool>(current);

        foreach (var effect in effects)
        {
            newState[effect.Key] = effect.Value;
        }

        return newState;
    }

    // The Planner Algorithm, which is A*
    public Queue<GOAPAction> Plan(GameObject agent, List<GOAPAction> actions, Dictionary<string, bool> worldState, Dictionary<string, bool> goal)
    {
        var openList = new List<Node>();
        var closedList = new List<Node>();

        // Add the Root Node
        openList.Add(new Node { parentNode = null, cost = 0, state = new Dictionary<string, bool>(worldState), action = null });

        while (openList.Count > 0)
        {
            // Sort the Unexplored Set based on the Cost
            openList.Sort((a, b) => a.cost.CompareTo(b.cost));

            var node = openList[0];

            openList.RemoveAt(0);
            closedList.Add(node);

            if (isGoalAchieved(node.state, goal))
            {
                var result = new Queue<GOAPAction>();

                // Backtrack to reconstruct the plan
                while (node != null && node.action != null)
                {
                    result.Enqueue(node.action);
                    node = node.parentNode;
                }

                // Reverse the List, so the Plan is in the correct order
                var reversed = new Queue<GOAPAction>(result.Reverse());

                return reversed;
            }

            foreach (var action in actions)
            {
                // Skip Actions that are not currently possible
                if (!action.CheckProceduralPrecondition(agent))
                {
                    continue;
                }

                // Only use the Actions, where the Preconditions are already satisified by the Current Nodes World State
                if (action.preconditions.All(p => node.state.ContainsKey(p.Key) && node.state[p.Key] == p.Value))
                {
                    // Simulate the actions
                    var newState = ApplyEffects(node.state, action.effects);

                    var child = new Node
                    {
                        parentNode = node,
                        cost = node.cost + action.cost,
                        state = newState,
                        action = action,
                    };

                    if (!ContainsState(openList, newState) && !ContainsState(closedList, newState))
                    {
                        openList.Add(child);
                    }
                }
            }
        }

        return null;
    }

    private bool ContainsState(List<Node> list, Dictionary<string, bool> state)
    {
        return list.Any(n => StatesAreEqual(n.state, state));
    }

    private bool StatesAreEqual(Dictionary<string, bool> a, Dictionary<string, bool> b)
    {
        return a.Count == b.Count && a.All(kvp => b.ContainsKey(kvp.Key) && b[kvp.Key] == kvp.Value);
    }
}