using System;
using NaughtyAttributes;
using UnityEngine;

public class DialogueSystem : MonoBehaviour
{
    public static DialogueSystem Instance { get; private set; }
    public static event Action<DialogueNode> OnDialogueNodeChanged;

    [SerializeField] private DialogueNode startNode;
    [SerializeField] private bool debugMode;


    [SerializeField, ReadOnly]
    private DialogueContext context = new DialogueContext();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (debugMode) { StartDialogue(); }
    }

    public void StartDialogue()
    {
        PlayDialogue(startNode);
    }

    public void PlayDialogue(DialogueNode node)
    {
        if (node == null) return;

        context.CurrentNode = node;
        OnDialogueNodeChanged?.Invoke(context.CurrentNode);
    }

    public void OnChoiceSelected(DialogueChoice choice)
    {
        if (choice == null) return;
        if (context.CurrentNode.NodeType != DialogueNodeType.Choice) return;

        context.SelectedChoiceIndex = Array.IndexOf(context.CurrentNode.Choices, choice);

        if (EventManager.Instance != null)
        {
            EventManager.Instance.Notify(choice.EventToFire, () =>
            {
                AdvanceDialogue();
            });
        }
        else
        {
            AdvanceDialogue();
        }
    }

    private void AdvanceDialogue()
    {
        if (context.CurrentNode == null) return;

        foreach (var branch in context.CurrentNode.Branches)
        {
            if (branch.ConditionsMet(context))
            {
                PlayDialogue(branch.Node);
                context.SelectedChoiceIndex = -1;
                return;
            }
        }
    }

    [Button]
    private void SelectChoice1()
    {
        if (context.CurrentNode.Choices.Length > 0)
        {
            OnChoiceSelected(context.CurrentNode.Choices[0]);
        }
    }

    [Button]
    private void SelectChoice2()
    {
        if (context.CurrentNode.Choices.Length > 1)
        {
            OnChoiceSelected(context.CurrentNode.Choices[1]);
        }
    }

    [Button]
    private void SelectChoice3()
    {
        if (context.CurrentNode.Choices.Length > 2)
        {
            OnChoiceSelected(context.CurrentNode.Choices[2]);
        }
    }

    [Button]
    private void Next()
    {
        if (context.CurrentNode.NodeType == DialogueNodeType.Choice) return;

        AdvanceDialogue();
    }
}