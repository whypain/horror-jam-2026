using UnityEngine;

public static class GlobalState
{
    public static int WrongChoiceCount { get; private set; } = 0;
    public static int MaxWrongChoices = 2;

    public static bool HasExceededMaxWrongChoices()
    {
        return WrongChoiceCount >= MaxWrongChoices;
    }

    public static void IncrementWrongChoiceCount()
    {
        WrongChoiceCount++;
        Debug.Log($"Wrong Choice: {WrongChoiceCount}/{MaxWrongChoices}");
    }

    public static void ResetWrongChoiceCount()
    {
        WrongChoiceCount = 0;
        Debug.Log("Wrong Choice Count Reset");
    }
}
