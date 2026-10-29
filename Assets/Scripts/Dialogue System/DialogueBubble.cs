using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueBubble : MonoBehaviour
{
    [SerializeField] private GameObject bubbleRoot;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private DialogueNodeType nodeType;
    [SerializeField] private float charsPerSecond = 40f;
    [SerializeField] private float delayBeforeSkip = 0.2f;

    private bool isTyping;
    private float canSkipTime;
    private Coroutine typingRoutine;

    private void Awake()
    {
        bubbleRoot.SetActive(false);
    }

    private void OnEnable()
    {
        DialogueSystem.OnDialogueNodeChanged += UpdateBubble;
        DialogueUI.OnDialogueClicked += OnClickHandler;
    }

    private void OnDisable()
    {
        DialogueSystem.OnDialogueNodeChanged -= UpdateBubble;
        DialogueUI.OnDialogueClicked -= OnClickHandler;
    }

    private void UpdateBubble(DialogueNode node)
    {
        if (node.NodeType != nodeType)
        {
            Hide();
            return;
        }

        dialogueText.text = node.DialogueText;
        Show();
    }

    private void Show()
    {
        bubbleRoot.SetActive(true);
        Debug.Log("Show " + gameObject.name);

        canSkipTime = Time.unscaledTime + delayBeforeSkip;

        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(dialogueText.text));
    }

    private void Hide()
    {
        Debug.Log("Hide " + gameObject.name);
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        bubbleRoot.SetActive(false);
    }

    private IEnumerator TypeLine(string line)
    {
        Debug.Log("Start typing");
        isTyping = true;
        // continueIcon.gameObject.SetActive(false);

        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        int total = dialogueText.textInfo.characterCount;
        float progress = 0f;

        while (dialogueText.maxVisibleCharacters < total)
        {
            progress += Time.unscaledDeltaTime * charsPerSecond;
            dialogueText.maxVisibleCharacters = Mathf.Min(total, (int)progress);
            yield return null;
        }

        if (isTyping)
        {
            FinishTyping();
        }
    }

    private void FinishTyping()
    {
        Debug.Log("Finish Typing");
        isTyping = false;
        dialogueText.maxVisibleCharacters = int.MaxValue;
        typingRoutine = null;
        // continueIcon.anchoredPosition = iconBasePos;
        // continueIcon.gameObject.SetActive(true);        
    }

    private void OnClickHandler()
    {
        if (bubbleRoot.activeSelf == false) return;

        if (isTyping && Time.unscaledTime >= canSkipTime)
        {
            FinishTyping();
        }
        else if (!isTyping)
        {
            DialogueSystem.Instance.Next();
        }
    }
}
