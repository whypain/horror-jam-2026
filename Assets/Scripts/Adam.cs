using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Adam : MonoBehaviour, IResetable
{
    public static Adam Instance { get; private set; }

    [SerializeField] private Animator animator;
    [SerializeField] private float resetDelay = 5f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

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
        else if (count >= 2)
        {
            animator.SetTrigger("gameOver");
        }
    }

    public async UniTask GameOverSequence()
    {
        // animator.SetTrigger("gameOver");
        // animator.SetBool("isStressed", false);

        // await UniTask.Delay(TimeSpan.FromSeconds(resetDelay));
    }

    public void Reset()
    {
        animator.SetBool("isStressed", false);
        animator.SetTrigger("reset");
    }
}
