using System;
using UnityEngine;

public class SuspectEyesRedReaction : EventReaction
{
    [SerializeField] private Animator animator;
    [SerializeField] private string triggerName;

    protected override void Execute(Action finished)
    {
        if (animator == null)
        {
            Debug.Log("RedEyeReaction: animator not assigned");
        }
        else
        {
            animator.SetTrigger(triggerName);
        }

        finished?.Invoke();
    }
}
