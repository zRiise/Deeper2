using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirPlatform : MonoBehaviour
{
    [SerializeField] private WayPointManager waypointPath;
    [SerializeField] private GameObject player;
    [SerializeField] private float speed;
    private int targetWaypointIndex;
    private Transform previousWaypoint;
    private Transform targetWaypoint;
    private float timeToWaypoint;
    private float elapsedTime;
    private bool startMove;
    private bool endPath;

    void Start()
    {
        TargetNextWaypoint();
        startMove = false;
        endPath = false;
    }

    void FixedUpdate()
    {
        if (startMove && !endPath)
        {
            elapsedTime += Time.deltaTime;

            float elapsedPercentage = elapsedTime / timeToWaypoint;
            elapsedPercentage = Mathf.SmoothStep(0, 1, elapsedPercentage);
            transform.position = Vector3.Lerp(previousWaypoint.position, targetWaypoint.position, elapsedPercentage); // move the platform 
            transform.rotation = Quaternion.Lerp(previousWaypoint.rotation, targetWaypoint.rotation, elapsedPercentage); // rotate the platform based on the rotation of the waypoints

            if (elapsedPercentage >= 1)
            {
                TargetNextWaypoint();
            }
        }
    }

    private void TargetNextWaypoint()
    {
        previousWaypoint = waypointPath.GetWaypoint(targetWaypointIndex);
        targetWaypointIndex = waypointPath.GetNextWaypointIndex(targetWaypointIndex);
        targetWaypoint = waypointPath.GetWaypoint(targetWaypointIndex);

        elapsedTime = 0;

        float distanceToWaypoint = Vector3.Distance(previousWaypoint.position, targetWaypoint.position);
        timeToWaypoint = distanceToWaypoint / speed;

        
        if (targetWaypointIndex == 0)
            endPath = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        startMove = true;
        if (other.gameObject.CompareTag("Player"))
        {
            other.transform.SetParent(transform);
            other.transform.SetParent(player.transform);
            player.transform.SetParent(transform);

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.transform.SetParent(null);
        }
    }
}
