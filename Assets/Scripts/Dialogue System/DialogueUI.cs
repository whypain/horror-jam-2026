using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject panel;              
    [SerializeField] private Button clickArea;              
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private RectTransform continueIcon;   

    [Header("Typing")]
    [SerializeField] private float charsPerSecond = 40f;

    [Header("Continue icon bobbing")]
    [SerializeField] private float bobHeight = 8f;
    [SerializeField] private float bobSpeed = 6f;

    [Header("Angry text")]
    [SerializeField] private float angryAmount = 4f;
    [SerializeField] private float angrySpeed = 25f;

    private bool isTyping;
    private Coroutine typingRoutine;
    private Vector2 iconBasePos;

    private void Awake()
    {
        iconBasePos = continueIcon.anchoredPosition;
        clickArea.onClick.AddListener(OnClicked);
        clickArea.gameObject.SetActive(false);
        panel.SetActive(false);
        continueIcon.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        DialogueSystem.OnDialogueNodeChanged += ShowNode;
        DialogueSystem.OnDialogueEnded += Hide;
    }

    private void OnDisable()
    {
        DialogueSystem.OnDialogueNodeChanged -= ShowNode;
        DialogueSystem.OnDialogueEnded -= Hide;
    }

    private void ShowNode(DialogueNode node)
    {

        if (node.NodeType == DialogueNodeType.Choice)
        {
            Debug.LogWarning("Choice node reached, but the choices UI isn't set up yet.");
            return;
        }

        clickArea.gameObject.SetActive(true);
        panel.SetActive(true);
        speakerText.text = node.NodeType.ToString();

        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(node.DialogueText));
    }

    private void Hide()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        isTyping = false;
        clickArea.gameObject.SetActive(false);
        continueIcon.gameObject.SetActive(false);
        panel.SetActive(false);
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        continueIcon.gameObject.SetActive(false);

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

        FinishTyping();
    }

    private void FinishTyping()
    {
        isTyping = false;
        dialogueText.maxVisibleCharacters = int.MaxValue;
        continueIcon.anchoredPosition = iconBasePos;
        continueIcon.gameObject.SetActive(true);        
    }

    private void OnClicked()
    {
        if (isTyping)
        {
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            FinishTyping();
        }
        else
        {
            DialogueSystem.Instance.Next();
        }
    }

    //Anim
    //Continue arrow up and down
    private void Update()
    {
        if (!continueIcon.gameObject.activeSelf) return;

        float y = Mathf.Sin(Time.unscaledTime * bobSpeed) * bobHeight;
        continueIcon.anchoredPosition = iconBasePos + new Vector2(0f, y);
    }

    //Angry
}