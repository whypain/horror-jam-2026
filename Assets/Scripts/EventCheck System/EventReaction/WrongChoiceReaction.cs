using System;

public class WrongChoiceReaction : EventReaction
{
    protected override void Execute(Action finished)
    {
        GlobalState.IncrementWrongChoiceCount();
        if (GlobalState.HasExceededMaxWrongChoices())
        {
            EventManager.Instance.Notify(GameEventType.LoopRestart);
        }

        finished?.Invoke();
    }
}
