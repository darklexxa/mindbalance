using UnityEngine;

public class Node : MonoBehaviour
{
    public enum NodeEffect
    {
        Logic,
        Emotion,
        Memory,
        Creative
    }

    public Packet.PacketType acceptedType;
    public NodeEffect nodeEffect;
    public Color normalColor = Color.white;
    public string nodeName;
    public float capacity = 50f;
    public float currentLoad = 0f;
    public float decayPerSecond = 3f;

    public bool IsOverloaded => currentLoad >= capacity;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            spriteRenderer.color = normalColor;
    }

    private void Update()
    {
        float decay = decayPerSecond;

        if (nodeEffect == NodeEffect.Logic)
            decay *= 1.5f;

        currentLoad -= decay * Time.deltaTime;
        currentLoad = Mathf.Clamp(currentLoad, 0f, capacity * 1.3f);

        float loadPercent = currentLoad / capacity;
        if (spriteRenderer != null)
    {
        spriteRenderer.color = IsOverloaded
            ? Color.Lerp(normalColor, Color.red, 0.7f)
            : normalColor;
    }
    }

    public void AddLoad(Packet packet)
    {
        bool correctNode = packet.type == acceptedType;
        
        if (nodeEffect == NodeEffect.Creative)
        {
            correctNode = true;
        }

        float amount = packet.loadValue;

        if (!correctNode)
            amount *= 1.5f;

        if (nodeEffect == NodeEffect.Memory)
            amount *= 0.8f;

        currentLoad += amount;

        GameManager.Instance.RegisterPacketResult(correctNode);

        //if (nodeEffect == NodeEffect.Emotion && IsOverloaded)
        //{
          //  GameManager.Instance.TriggerEmotionPanic();
        //}
    }
}