using System;

public class WrongChoiceReaction : EventReaction
{
    protected override void Execute(Action finished)
    {
        GlobalState.IncrementWrongChoiceCount();
        finished?.Invoke();
    }
}
