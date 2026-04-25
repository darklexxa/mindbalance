using UnityEngine;

public class LoadBar : MonoBehaviour
{
    public Node targetNode;

    private Vector3 startScale;

    private void Start()
    {
        startScale = transform.localScale;
    }

    private void Update()
    {
        if (targetNode == null)
            return;

        float percent = targetNode.currentLoad / targetNode.capacity;
        percent = Mathf.Clamp01(percent);

        transform.localScale = new Vector3(
            startScale.x * percent,
            startScale.y,
            startScale.z
        );
    }
}