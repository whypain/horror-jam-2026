using System;

public class WrongChoiceReaction : EventReaction
{
    protected override async void Execute(Action finished)
    {
        GlobalState.IncrementWrongChoiceCount();
        finished?.Invoke();
    }
}
