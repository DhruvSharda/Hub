using UnityEngine;

// Represents ONE cell in the grid
public class Node
{
    public bool walkable;            // Can AI walk here or is it blocked?
    public Vector2 worldPosition;    // Actual position in the Unity world

    public int gridX;                // X index in grid array
    public int gridY;                // Y index in grid array

    public int gCost;                // Cost from START node → this node
    public int hCost;                // Estimated cost from this node → TARGET
    public Node parent;              // Used to trace back the final path

    // Final cost used in A* (lower = better path)
    public int fCost => gCost + hCost;

    // Constructor: runs when node is created
    public Node(bool _walkable, Vector2 _worldPos, int _x, int _y)
    {
        walkable = _walkable;        // Assign if this node is walkable
        worldPosition = _worldPos;   // Assign world position
        gridX = _x;                  // Assign grid X index
        gridY = _y;                  // Assign grid Y index
    }
}