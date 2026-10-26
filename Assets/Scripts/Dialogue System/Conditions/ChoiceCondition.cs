using UnityEngine;

[CreateAssetMenu(fileName = "New Condition", menuName = "Dialogue/Selected Choice Condition")]
public class ChoiceCondition : ProgressCondition
{
    public int ChoiceIndex;

    public override bool Evaluate(DialogueContext context)
    {
        return context.SelectedChoiceIndex == ChoiceIndex;
    }
}
