using UnityEngine;

public class Adam : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private void OnEnable()
    {
        GlobalState.OnWrongChoiceCountChanged += HandleWrongChoiceCountChanged;
    }

    private void OnDisable()
    {
        GlobalState.OnWrongChoiceCountChanged -= HandleWrongChoiceCountChanged;
    }

    private void HandleWrongChoiceCountChanged(int count)
    {
        if (count == 1)
        {
            animator.SetBool("isStressed", true);
        }
        else if (count == 0)
        {
            animator.SetBool("isStressed", false);
        }
    }
}
