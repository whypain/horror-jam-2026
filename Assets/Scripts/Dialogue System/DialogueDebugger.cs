using UnityEngine;

public class DialogueDebugger : MonoBehaviour
{
    private void OnEnable()
    {
        DialogueSystem.OnDialogueNodeChanged += OnDialogueNodeChanged;
        DialogueSystem.OnDialogueEnded += OnDialogueEnded;
        DialogueSystem.OnChoiceSelectedEvent += OnChoiceSelected;
    }

    private void OnDisable()
    {
        DialogueSystem.OnDialogueNodeChanged -= OnDialogueNodeChanged;
        DialogueSystem.OnDialogueEnded -= OnDialogueEnded;
        DialogueSystem.OnChoiceSelectedEvent -= OnChoiceSelected;
    }

    private void OnDialogueNodeChanged(DialogueNode node)
    {
        if (node.NodeType == DialogueNodeType.Choice)
        {
            for(int i = 0; i < node.Choices.Length; i++)
            {
                DialogueChoice choice = node.Choices[i];
                Debug.Log($"Choice {i + 1}: {choice.ChoiceText}");
            }
        }
        else
        {
            Debug.Log($"{node.NodeType}: {node.DialogueText}");
        }
    }

    private void OnChoiceSelected(DialogueChoice choice)
    {
        Debug.Log($"Choice Selected: {choice.ChoiceText}");
    }

    private void OnDialogueEnded()
    {
        Debug.Log("Dialogue Ended");
    }
}
