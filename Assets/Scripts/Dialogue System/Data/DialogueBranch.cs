using System;

[Serializable]
public class DialogueBranch
{
    public ProgressCondition[] Conditions;
    public DialogueNode Node;

    public bool ConditionsMet(DialogueContext context)
    {
        return Conditions == null || Conditions.Length == 0 || Array.TrueForAll(Conditions, condition => condition == null || condition.Evaluate(context));
    }
}
