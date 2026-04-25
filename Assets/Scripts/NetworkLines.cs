using UnityEngine;

public class NetworkLines : MonoBehaviour
{
    public Node[] nodes;
    public Material lineMaterial;
    public float lineWidth = 0.04f;

    private void Start()
    {
        CreateLine(nodes[0].transform, nodes[1].transform);
        CreateLine(nodes[1].transform, nodes[2].transform);
        CreateLine(nodes[2].transform, nodes[0].transform);
    }

    private void CreateLine(Transform a, Transform b)
    {
        GameObject lineObj = new GameObject("NeonLine");

        LineRenderer line = lineObj.AddComponent<LineRenderer>();
        line.positionCount = 2;

        line.SetPosition(0, a.position);
        line.SetPosition(1, b.position);

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        line.material = lineMaterial;
        line.sortingOrder = -1;
    }
}