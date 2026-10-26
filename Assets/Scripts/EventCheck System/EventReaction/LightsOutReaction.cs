using System;
using UnityEngine;

public class LightsOutReaction : EventReaction
{
    [SerializeField] private GameObject lights;
    protected override void Execute(Action finished)
    {
        if (lights == null) return;
        
        lights.SetActive(false);

        finished?.Invoke();
    }
}
