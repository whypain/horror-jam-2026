using System;
using UnityEngine;

public class LightsBlinkReaction : EventReaction
{
    [SerializeField] private Lamp lamp;

    protected override void Execute(Action finished)
    {
        if (lamp == null) return;

        lamp.Blink();
        finished?.Invoke();
    }
}
