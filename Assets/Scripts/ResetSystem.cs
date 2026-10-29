using System.Linq;
using UnityEngine;

public class ResetSystem : MonoBehaviour
{
    private void Awake()
    {
        GlobalState.OnWrongChoiceCountChanged += HandleWrongChoiceCountChanged;
    }

    private void OnDestroy()
    {
        GlobalState.OnWrongChoiceCountChanged -= HandleWrongChoiceCountChanged;
    }

    private void HandleWrongChoiceCountChanged(int count)
    {
        if (GlobalState.HasExceededMaxWrongChoices())
        {
            Reset();
            GlobalState.ResetWrongChoiceCount();
        }
    }

    private void Reset()
    {
        Debug.Log($"<color=red>Resetting all resetable objects...</color>");
        var resetables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<IResetable>()
            .ToArray();

        foreach (var resetable in resetables)
        {
            resetable.Reset();
        }
    }
}
