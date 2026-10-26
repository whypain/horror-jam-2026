using System;
using UnityEngine;

public abstract class EventReaction : MonoBehaviour
{
    [SerializeField] private GameEventType eventType;
    [SerializeField] private bool waitForFinish;

    protected virtual void OnEnable()
    {
        EventManager.EventFired += OnEventFired;
    }

    protected virtual void OnDisable()
    {
        EventManager.EventFired -= OnEventFired;
    }

    private void OnEventFired(GameEventType type, Action done)
    {
        if (type != eventType)
        {
            done();
            return;
        }

        if (waitForFinish)
        {
            Execute(done);
            return;
        }

        Execute(null);
        done();
    }

    protected abstract void Execute(Action finished);
}
