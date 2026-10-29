using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class ResetSystem : EventReaction
{
    [SerializeField] private Image blackFade;

    private async UniTask ResetAll()
    {
        Debug.Log($"<color=red>Resetting all resetable objects...</color>");

        blackFade.gameObject.SetActive(true);
        await Tween.Alpha(blackFade, 1f, 0.5f);

        var resetables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<IResetable>()
            .ToArray();

        foreach (var resetable in resetables)
        {
            resetable.Reset();
        }

        await UniTask.Delay(TimeSpan.FromSeconds(2f));
        await Tween.Alpha(blackFade, 0f, 1f);
        blackFade.gameObject.SetActive(false);
    }

    protected override async void Execute(Action finished)
    {
        await Adam.Instance.GameOverSequence();
        await ResetAll();
        finished?.Invoke();
    }
}
