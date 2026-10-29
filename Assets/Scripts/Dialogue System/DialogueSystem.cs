using System;
using NaughtyAttributes;
using UnityEngine;

public class DialogueSystem : MonoBehaviour, IResetable
{
    public static DialogueSystem Instance { get; private set; }
    public static event Action<DialogueNode> OnDialogueNodeChanged;
    public static event Action<DialogueChoice> OnChoiceSelectedEvent;
    public static event Action OnDialogueEnded;

    [SerializeField] private DialogueNode startNode;
    [SerializeField] private bool debugMode;

    public enum DialogueEmotion { Normal, Angry }

    [SerializeField, ReadOnly]
    private DialogueContext context = new DialogueContext();

    public bool IsPlaying { get; private set; }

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

        IsPlaying = true;
        context.CurrentNode = node;
        OnDialogueNodeChanged?.Invoke(context.CurrentNode);
        EventManager.Instance?.Notify(node.EventToFire);
    }

    public void OnChoiceSelected(DialogueChoice choice)
    {
        if (choice == null) return;
        if (context.CurrentNode == null || context.CurrentNode.NodeType != DialogueNodeType.Choice) return;

        context.SelectedChoiceIndex = Array.IndexOf(context.CurrentNode.Choices, choice);

        OnChoiceSelectedEvent?.Invoke(choice);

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

        EndDialogue();
    }

    //ADDING
    private void EndDialogue()               
    {
        IsPlaying = false;
        context.CurrentNode = null;
        context.SelectedChoiceIndex = -1;
        OnDialogueEnded?.Invoke();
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
    public void Next()                                                
    {
        if (context.CurrentNode == null) return;
        if (context.CurrentNode.NodeType == DialogueNodeType.Choice) return;

        AdvanceDialogue();
    }

    public void Reset()
    {
        context.CurrentNode = null;
        context.SelectedChoiceIndex = -1;
        IsPlaying = false;

        StartDialogue();
    }
}