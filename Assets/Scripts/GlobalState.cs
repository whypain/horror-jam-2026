using System;
using UnityEngine;

public static class GlobalState
{
    public static event Action<int> OnWrongChoiceCountChanged;
    public static int WrongChoiceCount { get; private set; } = 0;
    public static int MaxWrongChoices = 2;
    public static bool IsResetting;
    public static bool LightsOn = true;
    public static bool IsGameOver => WrongChoiceCount >= MaxWrongChoices;

    public static bool HasExceededMaxWrongChoices()
    {
        return WrongChoiceCount >= MaxWrongChoices;
    }

    public static void IncrementWrongChoiceCount()
    {
        WrongChoiceCount++;
        Debug.Log($"Wrong Choice: {WrongChoiceCount}/{MaxWrongChoices}");
        OnWrongChoiceCountChanged?.Invoke(WrongChoiceCount);
    }

    public static void ResetWrongChoiceCount()
    {
        WrongChoiceCount = 0;
        Debug.Log("Wrong Choice Count Reset");
        OnWrongChoiceCountChanged?.Invoke(WrongChoiceCount);
    }

    public static void ResetAll()
    {
        ResetWrongChoiceCount();
        LightsOn = true;
    }
}
