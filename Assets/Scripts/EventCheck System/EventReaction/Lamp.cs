using UnityEngine;

public class Lamp : MonoBehaviour
{
    [SerializeField] private SpriteRenderer lamp;
    [SerializeField] private Animator anim;
    [SerializeField] private Sprite lightsOnSprite;
    [SerializeField] private Sprite lightsOutSprite;

    public void TurnOn()
    {
        if (lamp == null || lightsOnSprite == null) return;

        lamp.sprite = lightsOnSprite;
        GlobalState.LightsOn = true;
    }

    public void TurnOff()
    {
        if (lamp == null || lightsOutSprite == null) return;

        lamp.sprite = lightsOutSprite;
        GlobalState.LightsOn = false;
    }

    public void Blink()
    {
        if (anim == null) return;

        anim.SetTrigger("blink");
    }
}