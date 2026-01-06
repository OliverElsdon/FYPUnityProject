using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
    public List<Vector3> path = new List<Vector3>();
    private bool hasSetDestination = false;
    public float waypointThreshold;
    public float speed = 2.0f;
    public float dist;
    private UnityEngine.AI.NavMeshAgent nav;
    public int currentIndex = 0;
    private Vector3 currentDestination;

    void Start()
    {
        nav = GetComponent<UnityEngine.AI.NavMeshAgent>();
        nav.stoppingDistance = 0.1f;

        if (nav == null)
        {
            Debug.LogError("NavMeshAgent is missing!");
            return;
        }
        nav.speed = speed;
    }

    public void StartMoving(List<Vector3> newPath)
    {
        if (newPath == null || newPath.Count == 0)
        {
            Debug.LogError("Path is empty!");
            return;
        }

        path = new List<Vector3>(newPath); 
        currentIndex = 0;
    }

    void Update()
    {
        if (path == null || path.Count == 0 || nav.pathPending)
            return;

        if (currentIndex >= path.Count)
            return;

        if (!hasSetDestination && currentIndex < path.Count)
        {
            MoveAsCloseAsPossible(path[currentIndex]);
            hasSetDestination = true;
            return;
        }

        dist = Vector3.Distance(transform.position, currentDestination);

        if (dist < waypointThreshold)
        {
            currentIndex++;
            hasSetDestination = false;

            if (currentIndex >= path.Count)
            {
                nav.ResetPath();
                path.Clear();
                return;
            }
        } 
    }

    public void MoveAsCloseAsPossible(Vector3 target)
    {
        UnityEngine.AI.NavMeshHit hit;

        // Try to find the nearest NavMesh point within a reasonable distance
        if (UnityEngine.AI.NavMesh.SamplePosition(target, out hit, 10f, UnityEngine.AI.NavMesh.AllAreas))
        {
            currentDestination = hit.position; 
            nav.SetDestination(currentDestination);
        }
        else
        {
            Debug.LogError($"Could not find a valid NavMesh point near {target}");
        }
    }
}
