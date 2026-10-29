using System;
using UnityEngine;

public class LightsOutReaction : EventReaction
{
    [SerializeField] private Lamp lamp;

    protected override void Execute(Action finished)
    {
        if (lamp == null) return;
        
        lamp.TurnOff();

        finished?.Invoke();
    }
}
