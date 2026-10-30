using PrimeTween;
using UnityEngine;

public class Demon : MonoBehaviour, IResetable
{
    public static Demon Instance { get; private set; }

    [SerializeField] private GameObject jumpScare;
    [SerializeField] private GameObject normal;
    [SerializeField] private SoundConfig jumpScareSound;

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

    public void JumpScare()
    {
        jumpScare.SetActive(true);
        normal.SetActive(false);

        Tween.ShakeCamera(Camera.main, 1f, 2, 20f);
        SoundManager.Instance.PlaySoundFromPool(jumpScareSound);
    }

    public void Reset()
    {
        jumpScare.SetActive(false);
        normal.SetActive(true);
    }
}
