// The Classes used for the Goal Oriented Action Planner

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GOAPState
{
    public Dictionary<string, bool> values = new Dictionary<string, bool>();
}

// Defines what the Action does in the world
public abstract class GOAPAction : MonoBehaviour
{
    // Stores the Actions that must be true before the action is performed
    public Dictionary<string, bool> preconditions;

    // The result that occurs after the action is done
    public Dictionary<string, bool> effects;

    public float cost;

    public abstract bool CheckProceduralPrecondition(GameObject agent);
    public abstract bool Perform(GameObject agent);
    public abstract bool IsDone();

    public virtual void ResetAction() { }
}

public class GOAPGoal
{
    public Dictionary<string, bool> goalState;
}