using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SocialDistancing : MonoBehaviour
{
    public float MinDist; // Minimum distance to nearest npc
    private NavMeshAgent nav; // nav agent
    public GameObject[] npcs; // list of npcs
    public Transform target; // target it is going towards
    public float NearestDist = Mathf.Infinity; // distance to nearest npc
    private float x; // random x co-ordinate
    private float z; // random z co-ordinate
    private float elapsed = 0f; // time
    private float maxTime = 1f; // max tme
    public GameObject self; // it's self, so it isnt checking it self
    public GameObject[] walls; // list of walls
    public float NearestWallA = Mathf.Infinity; // distance to nearest wall
    public float NearestWallB = Mathf.Infinity; // distance to second nearest wall
    public string npcTag; // tag for npcs
    public string wallsTag; // tag for walls

    // Start is called before the first frame update
    void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        npcs = GameObject.FindGameObjectsWithTag(npcTag);
        walls = GameObject.FindGameObjectsWithTag(wallsTag);
    }

    // Update is called once per frame
    void Update()
    {
        npcs = GameObject.FindGameObjectsWithTag(npcTag);
        walls = GameObject.FindGameObjectsWithTag(wallsTag);
        NearestDist = Mathf.Infinity; // Re-setting nearest distance so it overwrites previous nearest distance
        for (int i = 0; i < npcs.Length; i++) // finds distance of nearest npc
        {
            float dist = 0;
            dist = Vector3.Distance(this.transform.position, npcs[i].transform.position); // difference in positions between this npc and npc[i] from the list
            if (dist < NearestDist && npcs[i].name != self.name)
            {
                NearestDist = dist;
            }
        }
        NearestWallA = Mathf.Infinity; 
        NearestWallB = Mathf.Infinity; // Resets the nearest walls for the algorithms
        for (int i = 0; i < walls.Length; i++) // finds the 2 closest walls stores then as NearestWallA and NearestWallB
        {
            float dist = 0;
            dist = Vector3.Distance(this.transform.position, walls[i].transform.position); // distance between the npc and wall[i] 
            if (dist < NearestWallA)
            {
                NearestWallA = dist;
            }
            else if (dist < NearestWallB)
            {
                 NearestWallB = dist;
            }
        }
        float wallDiff = NearestWallA - NearestWallB;
        float targetDist = Vector3.Distance(transform.position, target.transform.position);
        if ((NearestDist < MinDist || (NearestWallA > MinDist && wallDiff > MinDist)) && targetDist > MinDist) 
        {
            Active();
        } else
        {
            Inactive();
        }
    }

    void Active() // Active, something is too close, try to create distance.
    {
        //Debug.Log("Im active");
        x = Random.Range(-20, 20); // Generating Random Numbers for x and z to use as co-ordinates for Active.
        z = Random.Range(-20, 20);
        Vector3 place = new Vector3(x, 0.0f, z); // New random position
        nav.SetDestination(place); 
    }

    void Inactive() // Inactive, nothing within specified distance, continue as normal. 
    {
        //Debug.Log("Im inactive");
        elapsed += Time.deltaTime;
        if (elapsed < maxTime)
        {
            Vector3 place = target.position - transform.position; // Get relative movement vector
            place = nav.transform.position + place;
            nav.SetDestination(place);
            elapsed = 0;
        }
    }
}

