using UnityEngine;

[ExecuteAlways]
public class LoopAnimation : MonoBehaviour
{
    [SerializeField] private Material loopMaterial;

    [SerializeField] private float tilingFactor = 1f;
    [SerializeField] private Vector2 offset;

    private float lastTilingFactor;
    private Vector2 lastOffset;

    public float TilingFactor
    {
        get => loopMaterial.GetFloat("_TilingFactor");
        set => loopMaterial.SetFloat("_TilingFactor", value);
    }

    public Vector2 Offset
    {
        get => loopMaterial.GetVector("_Offset");
        set => loopMaterial.SetVector("_Offset", value);
    }

    private void Start()
    {
        if (loopMaterial == null)
            return;

        Reset();
    }

    private void Update()
    {
        if (loopMaterial == null)
            return;

        if (lastTilingFactor != tilingFactor)
        {
            TilingFactor = tilingFactor;
            lastTilingFactor = tilingFactor;
        }

        if (lastOffset != offset)
        {
            Offset = offset;
            lastOffset = offset;
        }
    }

    public void Reset()
    {
        TilingFactor = 1f;
        Offset = Vector2.zero;
    }

    private void OnApplicationQuit()
    {
        Reset();
    }
}
