using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WayPoint : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 1f;
    public float waitAtPoint = 0.5f;
    public bool loop = true;          
    public bool isMoving = false;

    public int index;
    float wait;

    void Start()
    {
        if (waypoints == null || waypoints.Length == 0) enabled = false;
        else transform.position = waypoints[0].position;
    }

    void Update()
    {
        if (waypoints.Length == 0) return;
        if (wait > 0)
        {
            wait -= Time.deltaTime;
            return;
        }

        Transform target = waypoints[index];
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        if (isMoving)
        {
            
        }
    }
}
