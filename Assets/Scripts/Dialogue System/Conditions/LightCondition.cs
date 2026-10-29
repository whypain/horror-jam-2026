using UnityEngine;

[CreateAssetMenu(fileName = "New Condition", menuName = "Dialogue/Light Condition")]
public class LightCondition : ProgressCondition
{
    public bool Expected = false;

    public override bool Evaluate(DialogueContext _)
    {
        return GlobalState.LightsOn == Expected;
    }
}