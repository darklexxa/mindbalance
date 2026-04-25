using UnityEngine;

public class Packet : MonoBehaviour
{
    public enum PacketType
    {
        Logic,
        Emotion,
        Memory,
        Creative
    }

    public PacketType type;

    public float speed = 3f;
    public float loadValue = 20f;

    private Node targetNode;
    private SpriteRenderer sr;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateColor();
    }

    public void SetTarget(Node node)
    {
        targetNode = node;
    }

    private void Update()
    {
        if (targetNode == null)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetNode.transform.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetNode.transform.position) < 0.1f)
        {
            targetNode.AddLoad(this);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayHit();

            Destroy(gameObject);
        }
    }

    private void UpdateColor()
    {
        switch (type)
        {
            case PacketType.Logic:
                sr.color = Color.blue;
                break;
            case PacketType.Emotion:
                sr.color = Color.red;
                break;
            case PacketType.Memory:
                sr.color = Color.green;
                break;
            case PacketType.Creative:
                sr.color = new Color(0.7f, 0.2f, 1f);
                break;
        }
    }

    private void OnMouseDown()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayClick();

        transform.localScale = Vector3.one * 0.45f;
        GameManager.Instance.SelectPacket(this);
    }

    public void Deselect()
    {
        transform.localScale = Vector3.one * 0.35f;
        UpdateColor();
    }
}