using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AStar : MonoBehaviour
{
    public Manager nodeManager;

    // finding the path based on the a* algorithm
    public List<Vector3> FindPath(ObstacleData start, ObstacleData end, List<ObstacleData> openSet)
    {
        if (openSet.Count == 0)
        {
            Debug.LogError("Open set is empty at start of pathfinding!");
            return null;
        }

        List<ObstacleData> closedSet = new List<ObstacleData>();
        Dictionary<ObstacleData, float> gCosts = new Dictionary<ObstacleData, float>();
        Dictionary<ObstacleData, float> hCosts = new Dictionary<ObstacleData, float>();
        Dictionary<ObstacleData, ObstacleData> cameFrom = new Dictionary<ObstacleData, ObstacleData>();

        var startNeighbors = nodeManager.GetNeighbours(start);
        var endNeighbors = nodeManager.GetNeighbours(end);

        if (!openSet.Contains(start))
            openSet.Add(start);

        gCosts[start] = 0;
        hCosts[start] = Vector3.Distance(start.position, end.position);

        foreach (var node in openSet)
        {
            if (!gCosts.ContainsKey(node))
                gCosts[node] = float.MaxValue;

            if (!hCosts.ContainsKey(node))
                hCosts[node] = Vector3.Distance(node.position, end.position);
        }

        while (openSet.Count > 0)
        {
            // Get node with lowest fCost
            ObstacleData current = openSet[0];
            foreach (var node in openSet)
            {
                float currentF = gCosts[current] + hCosts[current];
                float nodeF = gCosts[node] + hCosts[node];

                if (nodeF < currentF)
                    current = node;
            }

            openSet.Remove(current);
            closedSet.Add(current);

            // Check if we reached the target
            if (current.Equals(end))
            {
                if (!cameFrom.ContainsKey(current))
                {
                    //Debug.LogWarning("Reached neighbor of target, but no path led to it. Skipping...");
                    return null;
                }
                //Debug.Log($"Path found from {start.position} to {current.position}");
                return RetracePath(cameFrom, start, current);
            }

            foreach (var neighbour in nodeManager.GetNeighbours(current))
            {
                Debug.DrawLine(current.position, neighbour.position, Color.yellow, 5f);

                if (closedSet.Contains(neighbour) || !neighbour.isWalkable)
                {
                    if (closedSet.Contains(neighbour))
                    { 
                        continue;
                    }
                }

                if (!neighbour.isWalkable)
                {
                    Debug.Log($"Skipping {neighbour.position} — not walkable");
                    continue;
                }

                if (!gCosts.ContainsKey(neighbour))
                {
                    Debug.LogError($"No gCost for current: {current.position} — possible object mismatch?");
                    gCosts[neighbour] = float.MaxValue;
                }

                if (!hCosts.ContainsKey(neighbour))
                {
                    Debug.LogError($"No cameFrom for current: {current.position}");
                    hCosts[neighbour] = Vector3.Distance(neighbour.position, end.position);
                }

                float tentativeGCost = gCosts[current] + Vector3.Distance(current.position, neighbour.position);

                if (tentativeGCost < gCosts[neighbour])
                {
                    gCosts[neighbour] = tentativeGCost;
                    cameFrom[neighbour] = current;

                    if (!openSet.Contains(neighbour))
                    {
                        Debug.Log("Node added");
                        openSet.Add(neighbour);
                    }
                }
            }
        }

        Debug.LogWarning("No path found after full search.");
        return null;
    }

    private List<Vector3> RetracePath(Dictionary<ObstacleData, ObstacleData> cameFrom,
                                      ObstacleData start,
                                      ObstacleData end)
    {

        Debug.DrawLine(start.position, start.position + Vector3.up * 2, Color.green, 5f);
        Debug.DrawLine(end.position, end.position + Vector3.up * 2, Color.red, 5f);

        List<Vector3> path = new List<Vector3>();
        ObstacleData current = end;
        if (!cameFrom.ContainsKey(current))
        {
            Debug.LogError($"Pathfinding failed: No path found to {end.position}");
            return null;
        }

        while (cameFrom.ContainsKey(current) && current != start)
        {
            path.Add(current.position);
            current = cameFrom[current];
        }

        path.Add(start.position);
        path.Reverse();
        return path;
    }
}

