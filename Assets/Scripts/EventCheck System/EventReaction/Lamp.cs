using UnityEngine;
using UnityEngine.Events;

public class Lamp : MonoBehaviour
{
    [SerializeField] private SpriteRenderer lamp;
    [SerializeField] private Animator anim;
    [SerializeField] private Sprite lightsOnSprite;
    [SerializeField] private Sprite lightsOutSprite;

    [SerializeField] private UnityEvent onLightsOut;
    [SerializeField] private UnityEvent onLightsOn;

    public void TurnOn()
    {
        if (GlobalState.LightsOn) return;
        if (lamp == null || lightsOnSprite == null) return;

        lamp.sprite = lightsOnSprite;
        GlobalState.LightsOn = true;
        onLightsOn?.Invoke();
    }

    public void TurnOff()
    {
        if (!GlobalState.LightsOn) return;
        if (lamp == null || lightsOutSprite == null) return;

        lamp.sprite = lightsOutSprite;
        GlobalState.LightsOn = false;
        onLightsOut?.Invoke();
    }

    public void Blink()
    {
        if (anim == null) return;

        anim.ResetTrigger("stopBlinking");
        anim.SetTrigger("blink");
    }

    public void StopBlinking()
    {
        if (anim == null) return;

        anim.SetTrigger("stopBlinking");
    }
}