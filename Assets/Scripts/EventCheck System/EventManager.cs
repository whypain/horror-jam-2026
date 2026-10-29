using System;
using UnityEngine;
using NaughtyAttributes;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    public static event Action<GameEventType, Action> EventFired;

    [SerializeField] private GameEventType testEvent;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Notify(GameEventType type, Action resume = null)
    {
        Action<GameEventType, Action> handlers = EventFired;
        if (handlers == null)
        {
            resume?.Invoke();
            return;
        }

        int remaining = handlers.GetInvocationList().Length;
        void Done()
        {
            remaining--;
            if (remaining == 0) resume?.Invoke();
        }

        handlers(type, Done);
    }

    public void LoopRestart()
    {
        Notify(GameEventType.LoopRestart, null);
    }

    [Button]
    private void TestNotifyButton()
    {
        Notify(testEvent, () => Debug.Log("Test Resume"));
    }
}

