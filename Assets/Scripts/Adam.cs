using UnityEngine;


public class Adam : MonoBehaviour, IResetable
{
    public static Adam Instance { get; private set; }

    [SerializeField] private Animator animator;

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
        UpdateAnim(GlobalState.WrongChoiceCount);
        GlobalState.OnWrongChoiceCountChanged += UpdateAnim;
    }

    private void OnDisable()
    {
        GlobalState.OnWrongChoiceCountChanged -= UpdateAnim;
    }

    public void Stutter()
    {
        animator.SetBool("isStuttering", true);
    }

    private void UpdateAnim(int count)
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

    public void Reset()
    {
        animator.SetBool("isStressed", false);
        animator.SetBool("isStuttering", false);
        animator.SetTrigger("reset");
    }
}
