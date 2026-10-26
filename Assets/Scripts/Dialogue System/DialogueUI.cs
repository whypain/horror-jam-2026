using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    private void OnEnable()
    {
        DialogueSystem.OnDialogueNodeChanged += UpdateDialogueUI;
    }

    private void OnDisable()
    {
        DialogueSystem.OnDialogueNodeChanged -= UpdateDialogueUI;
    }

    public void OnChoiceSelected(DialogueChoice choice)
    {
        DialogueSystem.Instance?.OnChoiceSelected(choice);
    }

    private void UpdateDialogueUI(DialogueNode node)
    {
        switch (node.NodeType)
        {
            case DialogueNodeType.Emily:
                Debug.Log($"{node.NodeType}: {node.DialogueText}");
                DisplayEmily(node);
                break;
            case DialogueNodeType.Adam:
                Debug.Log($"{node.NodeType}: {node.DialogueText}");
                DisplayAdam(node);
                break;
            case DialogueNodeType.Player:
                Debug.Log($"{node.NodeType}: {node.DialogueText}");
                DisplayPlayer(node);
                break;
            case DialogueNodeType.Choice:
                DisplayChoices(node);
                break;
            default:
                Debug.LogWarning("Unhandled DialogueNodeType: " + node.NodeType);
                DisplayPlayer(node);
                break;
        }
    }

    private void DisplayEmily(DialogueNode node)
    {
    }

    private void DisplayAdam(DialogueNode node)
    {
    }

    private void DisplayPlayer(DialogueNode node)
    {
    }

    private void DisplayChoices(DialogueNode node)
    {
        if (node.Choices == null || node.Choices.Length == 0)
        {
            Debug.LogWarning("No choices available for this dialogue node.");
            return;
        }

        for (int i = 0; i < node.Choices.Length; i++)
        {
            var choice = node.Choices[i];
            Debug.Log($"Choice {i + 1}: {choice.ChoiceText}");
        }
    }
}
