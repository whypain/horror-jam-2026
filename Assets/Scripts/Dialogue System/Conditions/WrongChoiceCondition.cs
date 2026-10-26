using UnityEngine;

[CreateAssetMenu(fileName = "New Condition", menuName = "Dialogue/Wrong Choice Condition")]
public class WrongChoiceCondition : ProgressCondition
{
    public int Expected = 0;

    public override bool Evaluate(DialogueContext _)
    {
        return GlobalState.WrongChoiceCount == Expected;
    }
}
