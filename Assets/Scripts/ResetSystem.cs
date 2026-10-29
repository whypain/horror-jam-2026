using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class ResetSystem : EventReaction
{
    [SerializeField] private Image blackFade;
    [SerializeField] private Animator loopAnimator;
    [SerializeField] private float animDuration;

    private async UniTask ResetAll()
    {
        Debug.Log($"<color=red>Resetting all resetable objects...</color>");

        loopAnimator.SetTrigger("loop");
        await UniTask.Delay(TimeSpan.FromSeconds(animDuration));

        // blackFade.gameObject.SetActive(true);
        // await Tween.Alpha(blackFade, 1f, 0.5f);

        var resetables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<IResetable>()
            .ToArray();

        foreach (var resetable in resetables)
        {
            resetable.Reset();
        }

        GlobalState.ResetAll();

        await UniTask.Delay(TimeSpan.FromSeconds(2f));
        // await Tween.Alpha(blackFade, 0f, 1f);
        // blackFade.gameObject.SetActive(false);
    }

    protected override async void Execute(Action finished)
    {
        await ResetAll();
        finished?.Invoke();
    }
}
