using System;
using UnityEngine;

[Serializable]
public class DialogueChoice
{
    [TextArea]
    public string ChoiceText;
    public GameEventType EventToFire;
}
