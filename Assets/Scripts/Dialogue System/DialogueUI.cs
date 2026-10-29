using System;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public static event Action OnDialogueClicked;

    [Header("References")]
    [SerializeField] private Button clickArea;              
    // [SerializeField] private RectTransform continueIcon;   

    // [Header("Continue icon bobbing")]
    // [SerializeField] private float bobHeight = 8f;
    // [SerializeField] private float bobSpeed = 6f;

    // private Vector2 iconBasePos;

    private void Awake()
    {
        clickArea.onClick.AddListener(OnClicked);
        // clickArea.gameObject.SetActive(false);
        // continueIcon.gameObject.SetActive(false);
    }

    private void OnClicked()
    {
        Debug.Log("Click");
        OnDialogueClicked?.Invoke();
    }

    //Anim
    //Continue arrow up and down
    // private void Update()
    // {
        // if (!continueIcon.gameObject.activeSelf) return;

        // float y = Mathf.Sin(Time.unscaledTime * bobSpeed) * bobHeight;
        // continueIcon.anchoredPosition = iconBasePos + new Vector2(0f, y);
    // }
}