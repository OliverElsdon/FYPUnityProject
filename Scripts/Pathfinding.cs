using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.AI;


public class Pathfinding : MonoBehaviour
{
    public GameObject target;       // The target object
    public ObstacleData tempObst;   // temporary obstacle that stores the obstacle that was last nearest the target
    public Manager manager;         // manager Class
    public AStar pathing;           // AStar class
    public PathFollower follower;   // Path Follower Script

    void Start()
    {
        // Determine the nearest obstacles to the current and target positions
        ObstacleData startObst = manager.GetClosestObstacle(transform.position);
        ObstacleData endObst = manager.GetClosestObstacle(target.transform.position);
       
        tempObst = endObst;

        Moving(startObst, endObst);
    }

    private void Moving(ObstacleData startObst, ObstacleData endObst)
    {
        if (startObst != null && endObst != null)
        {
            List<ObstacleData> obstacles = manager.obstacles;
            List<Vector3> path = pathing.FindPath(startObst, endObst, obstacles);

            // checking if path is found or not
            if (path == null || path.Count == 0)
            {
                Debug.LogError("No path found!");
            }
            else
            {
                follower.StartMoving(path);   
            }
        }
    }

    void FixedUpdate()
    {
        // Determine the nearest obstacles to the current and target positions
        ObstacleData startObst = manager.GetClosestObstacle(transform.position);
        ObstacleData endObst = manager.GetClosestObstacle(target.transform.position);

        if (!(endObst == tempObst))
        {
            tempObst = endObst;
            Moving(startObst, endObst);
        }
    }
}

[System.Serializable]
public class ObstacleData
{
    public Vector3 position;
    public bool isWalkable;

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

        ObstacleData other = (ObstacleData)obj;
        return position == other.position;
    }

    public override int GetHashCode()
    {
        return position.GetHashCode();
    }
}