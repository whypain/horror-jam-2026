using UnityEngine;
using UnityEngine.EventSystems;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueNode startNode;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (DialogueSystem.Instance == null) return;
        if (DialogueSystem.Instance.IsPlaying) return;

        DialogueSystem.Instance.PlayDialogue(startNode);
    }
}
