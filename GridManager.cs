using System.Collections.Generic;
using UnityEngine;

// Creates and manages the grid of nodes
public class GridManager : MonoBehaviour
{
    public LayerMask obstacleMask;
    public Vector2 gridWorldSize;
    public float nodeRadius;

    public Transform followTarget;

    private Node[,] grid;

    float nodeDiameter;
    int gridSizeX, gridSizeY;

    void Awake()
    {
        nodeDiameter = nodeRadius * 2;

        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);

        CreateGrid();
    }

    void Update()
    {
        if (followTarget == null) return;

        UpdateGridPositions();
    }

    void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];

        Vector2 center = followTarget.position;

        Vector2 worldBottomLeft = center
            - Vector2.right * gridWorldSize.x / 2
            - Vector2.up * gridWorldSize.y / 2;

        float radiusLimit = Mathf.Min(gridWorldSize.x, gridWorldSize.y) * 0.5f;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 worldPoint = worldBottomLeft
                    + Vector2.right * (x * nodeDiameter + nodeRadius)
                    + Vector2.up * (y * nodeDiameter + nodeRadius);

                float dist = Vector2.Distance(worldPoint, center);

                bool walkable = false;

                // 🔥 ONLY INSIDE CIRCLE
                if (dist <= radiusLimit)
                {
                    Vector2 nodeSize = new Vector2(nodeDiameter * 1.4f, nodeDiameter * 1.4f);
                    walkable = !Physics2D.OverlapBox(worldPoint, nodeSize, 0f, obstacleMask);
                }

                grid[x, y] = new Node(walkable, worldPoint, x, y);
            }
        }
    }

    void UpdateGridPositions()
    {
        Vector2 center = followTarget.position;

        Vector2 worldBottomLeft = center
            - Vector2.right * gridWorldSize.x / 2
            - Vector2.up * gridWorldSize.y / 2;

        float radiusLimit = Mathf.Min(gridWorldSize.x, gridWorldSize.y) * 0.5f;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 worldPoint = worldBottomLeft
                    + Vector2.right * (x * nodeDiameter + nodeRadius)
                    + Vector2.up * (y * nodeDiameter + nodeRadius);

                float dist = Vector2.Distance(worldPoint, center);

                grid[x, y].worldPosition = worldPoint;

                if (dist > radiusLimit)
                {
                    grid[x, y].walkable = false;
                }
                else
                {
                    Vector2 nodeSize = new Vector2(nodeDiameter * 1.4f, nodeDiameter * 1.4f);
                    grid[x, y].walkable = !Physics2D.OverlapBox(worldPoint, nodeSize, 0f, obstacleMask);
                }
            }
        }
    }

    public Node NodeFromWorldPoint(Vector2 worldPosition)
    {
        Vector2 offset = worldPosition - (Vector2)followTarget.position;

        float percentX = (offset.x + gridWorldSize.x / 2) / gridWorldSize.x;
        float percentY = (offset.y + gridWorldSize.y / 2) / gridWorldSize.y;

        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);

        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);

        return grid[x, y];
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                    continue;

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX >= 0 && checkX < gridSizeX &&
                    checkY >= 0 && checkY < gridSizeY)
                {
                    if (x != 0 && y != 0)
                    {
                        Node nodeX = grid[node.gridX + x, node.gridY];
                        Node nodeY = grid[node.gridX, node.gridY + y];

                        if (!nodeX.walkable || !nodeY.walkable)
                            continue;
                    }

                    neighbours.Add(grid[checkX, checkY]);
                }
            }
        }

        return neighbours;
    }

    void OnDrawGizmos()
    {
        if (followTarget == null)
            return;

        float radiusLimit = Mathf.Min(gridWorldSize.x, gridWorldSize.y) * 0.5f;

        // 🔥 DRAW TRUE CIRCLE
        Gizmos.color = new Color(0f, 0.5f, 1f, 0.15f);
        Gizmos.DrawSphere(followTarget.position, radiusLimit);

        if (grid == null)
            return;

        foreach (Node node in grid)
        {
            float dist = Vector2.Distance(node.worldPosition, followTarget.position);

            if (dist > radiusLimit)
                continue;

            Gizmos.color = node.walkable
                ? new Color(0f, 1f, 0f, 0.2f)
                : new Color(1f, 0f, 0f, 0.4f);

            Gizmos.DrawCube(node.worldPosition, Vector3.one * (nodeDiameter * 0.9f));
        }
    }
}