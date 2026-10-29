using System;
using UnityEngine;
using UnityEngine.Events;

public class LightsOutReaction : EventReaction
{
    [SerializeField] private UnityEvent onLightsOut;

    protected override void Execute(Action finished)
    {
        onLightsOut?.Invoke();

        finished?.Invoke();
    }
}
