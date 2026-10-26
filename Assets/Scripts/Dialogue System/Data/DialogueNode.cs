using NaughtyAttributes;
using UnityEngine;

public enum DialogueNodeType
{
    None,
    Emily,
    Adam,
    Player,
    Choice,
}


[CreateAssetMenu(fileName = "New Dialogue Node", menuName = "Dialogue/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [TextArea] [HideIf("NodeType", DialogueNodeType.Choice)]
    public string DialogueText;
    public DialogueNodeType NodeType;


    [ShowIf("NodeType", DialogueNodeType.Choice)]
    public DialogueChoice[] Choices;


    public DialogueBranch[] Branches;


    [HideIf("NodeType", DialogueNodeType.Choice)]
    public GameEventType EventToFire;
}