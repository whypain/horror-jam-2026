using System;
using UnityEngine;
using UnityEngine.Events;

public class InvokeEventReaction : EventReaction
{
    [SerializeField] private UnityEvent @event;

    protected override void Execute(Action finished)
    {
        @event?.Invoke();

        finished?.Invoke();
    }
}
