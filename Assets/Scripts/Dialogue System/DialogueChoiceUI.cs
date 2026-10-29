using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueChoiceUI : MonoBehaviour
{
    [SerializeField] private GameObject choiceRoot;
    [SerializeField] private Button choiceButton;
    [SerializeField] private int index;
    [SerializeField] private TMP_Text choiceText;

    private DialogueChoice choice;

    private void Start()
    {
        choiceButton.onClick.AddListener(OnChoiceClicked);
    }

    private void OnDestroy()
    {
        choiceButton.onClick.RemoveListener(OnChoiceClicked);
    }

    private void OnEnable()
    {
        DialogueSystem.OnDialogueNodeChanged += UpdateChoice;
    }

    private void OnDisable()
    {
        DialogueSystem.OnDialogueNodeChanged -= UpdateChoice;
    }

    private void UpdateChoice(DialogueNode node)
    {
        if (node.NodeType != DialogueNodeType.Choice)
        {
            choiceRoot.SetActive(false);
            return;
        }

        if (index < 0 || index >= node.Choices.Length)
        {
            choiceRoot.SetActive(false);
            return;
        }

        choice = node.Choices[index];

        choiceText.text = node.Choices[index].ChoiceText;
        choiceRoot.SetActive(true);
    }

    private void OnChoiceClicked()
    {
        Debug.Log($"Click: {choice.ChoiceText}");
        DialogueSystem.Instance.OnChoiceSelected(choice);
        // choice = null;
    }
}
