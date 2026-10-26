using System;

public class RightChoiceReaction : EventReaction
{
    protected override void Execute(Action finished)
    {
        GlobalState.ResetWrongChoiceCount();
        finished?.Invoke();
    }
}
