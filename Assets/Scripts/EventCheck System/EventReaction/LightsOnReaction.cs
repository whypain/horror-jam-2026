using System;
using UnityEngine;

public class LightsOnReaction : EventReaction
{
    [SerializeField] private Lamp lamp;

    protected override void Execute(Action finished)
    {
        if (lamp == null) return;
        
        lamp.TurnOn();

        finished?.Invoke();
    }
}
