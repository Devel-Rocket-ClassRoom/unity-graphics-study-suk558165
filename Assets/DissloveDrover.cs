using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Renderer targetRenderer;
    public bool pingpong;
    public float dureation = 1.5f;

    public string PropertyName = "_DissolveAmount";

    float elpased;
    private int PropertyId;

    private MaterialPropertyBlock block;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PropertyId = Shader.PropertyToID(PropertyName);
       block = new MaterialPropertyBlock();
    }

    // Update is called once per frame
    void Update()
    {
        elpased += Time.deltaTime;
        float amount = pingpong ? Mathf.PingPong(elpased / dureation, 1f) : Mathf.Clamp01(elpased / dureation);

        targetRenderer.GetPropertyBlock(block);
        block.SetFloat(PropertyId, amount);
        targetRenderer.SetPropertyBlock(block);
    }
}
