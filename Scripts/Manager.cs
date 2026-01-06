using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ObstacleData;

public class Manager : MonoBehaviour
{

    public List<ObstacleData> obstacles = new List<ObstacleData>(); // list of obstacles
    public string listTag;          // The tag for obstacles
    private float neighbourDistance; // distance to be considered neighbours
    public float distModifier; // modifier for neigbour distance to give fine control

    // Get average distance between obstacles
    public float GetAverageDistance()
    {
        float total = 0f;
        int count = 0;
        for (int i = 0; i < obstacles.Count; i++)
        {
            for (int j = i + 1; j < obstacles.Count; j++)
            {
                total += Vector3.Distance(obstacles[i].position, obstacles[j].position);
                count++;
            }
        }
        float avg = total / count;
        avg = avg * distModifier;
        return avg;
    }

    // Initialize the obstacle data
    void Start()
    {
        List<ObstacleData> tempObstacles = new List<ObstacleData>();
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag(listTag))
        {
            ObstacleData obstacle = new ObstacleData
            {
                position = obj.transform.position,
                isWalkable = true // Default walkable
            };
            tempObstacles.Add(obstacle);
        }
        obstacles = tempObstacles;
        neighbourDistance = GetAverageDistance();
    }

    void FixedUpdate()
    {
        List<ObstacleData> tempObstacles = new List<ObstacleData>();
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag(listTag))
        {
            ObstacleData obstacle = new ObstacleData
            {
                position = obj.transform.position,
                isWalkable = true // Default walkable
            };
            tempObstacles.Add(obstacle);
        }
        obstacles = tempObstacles;
    }

    // find nearest obstacle
    public ObstacleData GetClosestObstacle(Vector3 position)
    {
        float minDist = Mathf.Infinity;
        ObstacleData closestObstacle = null;
        foreach (var obstacle in obstacles)
        {
            float dist = Vector3.Distance(position, obstacle.position);
            if (dist < minDist)
            {
                minDist = dist;
                closestObstacle = obstacle;
            }
        }
        return closestObstacle;
    }

    // find the neighbours of a given obstacle to construct the node map
    public List<ObstacleData> GetNeighbours(ObstacleData currentObstacle)
    {
        List<ObstacleData> neighbours = new List<ObstacleData>();

        foreach (var potentialNeighbour in obstacles)
        {
            if (Vector3.Distance(currentObstacle.position, potentialNeighbour.position) <= neighbourDistance)
            {
                neighbours.Add(potentialNeighbour);
            }
        }
        if (neighbours.Count == 0)
        {
            foreach (var potentialNeighbour in obstacles)
            {
                float dist = Vector3.Distance(currentObstacle.position, potentialNeighbour.position);
                neighbours.Add(potentialNeighbour);
            }
        }

        return neighbours;
    }
}