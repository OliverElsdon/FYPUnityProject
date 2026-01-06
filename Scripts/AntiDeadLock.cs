using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AntiDeadLock : MonoBehaviour
{
    private NavMeshPath path;
    private float rollingtime;
    private float time;
    public GameObject target;
    public float speed;
    private float targetTime;
    private GameObject tempTarget;
    private float dist;
    private int destinationChange;
    public int maxChange;
    public float targetTimeLeeway;
    public float checkInterval;
    private NavMeshAgent nav;

    void Awake()
    {
        time = 0.0f;
        nav = GetComponent<NavMeshAgent>();
        if (nav == null) Debug.LogError("NavMeshAgent missing on object.");
        speed = nav.speed;
        tempTarget = target;
        Setup();
    }

    void Setup()
    {
        if (target == null || nav == null) return;

        nav.SetDestination(target.transform.position);
        path = new NavMeshPath();
        NavMesh.CalculatePath(transform.position, target.transform.position, NavMesh.AllAreas, path);

        dist = GetPathLength(path);

        targetTime = (dist / speed) * targetTimeLeeway;

    }

    public float GetPathLength(NavMeshPath path)
    {
        float length = 0f;
        Vector3 start = transform.position;
        Vector3 end = target.transform.position;

        if (path == null || path.corners.Length < 2)
        {
            length = Vector3.Distance(start, end);
            return length;
        }

        for (int i = 0; i < path.corners.Length - 1; i++)
        {
            length += Vector3.Distance(path.corners[i], path.corners[i + 1]);
        }

        return length;
    }

    void changeTarget(GameObject thing)
    {
        target = thing;
    }

    void Update()
    {
        rollingtime += Time.deltaTime;
        time += Time.deltaTime;

        if (target == null) return;

        // If target has changed
        if (tempTarget != target)
        {
            destinationChange++;
            tempTarget = target;
            time = 0.0f;
            Setup();
        }

        if (rollingtime >= checkInterval)
        {
            rollingtime = 0; 
            destinationChange = 0;
        }

        if (time < targetTime && destinationChange < maxChange)
        {
            nav.SetDestination(target.transform.position);
        }
        else
        {
            Debug.Log("deadlock detected");
            nav.SetDestination(transform.position); // stop movement
        }
    }
}