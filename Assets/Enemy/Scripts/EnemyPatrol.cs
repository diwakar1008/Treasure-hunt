using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Waypoint
{
    public Transform point;
    public float WaitTime;
    public float speedMultiplier;
}
public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] List<Waypoint> waypoints = new();
    Vector2 currentVelocity;
    int currentIndex;
    EnemyAI enemy;

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();
    }
    public IEnumerator PatrolLogic(float patrolSpeed)
    {
        while (true)
        {
            if (waypoints.Count > 0 && waypoints[currentIndex].point != null)
            {
                Waypoint target = waypoints[currentIndex];
                MoveObject(target, patrolSpeed);
                

                float distance = Vector2.Distance(transform.position, target.point.position);
                if (distance < 0.01f)
                {
                    currentVelocity = Vector3.zero;
                    if (waypoints[currentIndex].WaitTime > 0)
                    {
                        float timer = 0f;
                        while (timer < target.WaitTime)
                        {
                            timer += Time.deltaTime;
                            yield return null;
                        }
                    }
                    AdvanceWaypointIndex();
                }
            }
            yield return null;
        }
    }

    void MoveObject(Waypoint target, float patrolSpeed)
    {
        float finalSpeed = patrolSpeed * ((target.speedMultiplier > 0) ? target.speedMultiplier : 1);
        Vector3 nextPos = Vector3.MoveTowards(transform.position, target.point.position, finalSpeed * Time.deltaTime);
        currentVelocity = (nextPos - transform.position) / Time.deltaTime;
        enemy.FlipTowardsMovement(currentVelocity);
        transform.position = nextPos;
    }

    void AdvanceWaypointIndex()
    {
        if (waypoints.Count <= 0)
            return;

        currentIndex = (currentIndex + 1) % waypoints.Count;
    }
}
