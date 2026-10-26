using UnityEngine;

public abstract class ProgressCondition : ScriptableObject
{
    public abstract bool Evaluate(DialogueContext context);
}
