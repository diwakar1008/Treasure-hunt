using System.Collections;
using UnityEngine;

public class FieldOfView : MonoBehaviour
{
    [SerializeField] float viewRadius;
    [SerializeField] Transform originTransform;
    [SerializeField] float viewAngle;

    [SerializeField] LayerMask targetLayer;
    [SerializeField] LayerMask obstructionLayer;
    [SerializeField] float delay;
    Transform visibleTarget;
    public bool CanSee => VisibleTarget != null;

    public Transform VisibleTarget { get => visibleTarget; private set => visibleTarget = value; }

    private void Start()
    {
        StartCoroutine(FindTargetsWithDelay(delay));
    }

    IEnumerator FindTargetsWithDelay(float delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);
            FindVisibleTargets();
        }
    }
    void FindVisibleTargets()
    {
        VisibleTarget = null;

        Collider2D[] targetsInView = Physics2D.OverlapCircleAll(originTransform.position, viewRadius, targetLayer);

        Vector2 forwardDir = transform.right * Mathf.Sign(transform.lossyScale.x);

        foreach (Collider2D targetCollider in targetsInView)
        {
            Transform target = targetCollider.transform;
            Vector2 dirToTarget = (target.transform.position - originTransform.position).normalized;

            if (Vector2.Angle(forwardDir, dirToTarget) < viewAngle * 0.5f)
            {
                float distToTarget = Vector2.Distance(originTransform.position, target.transform.position);

                if (!Physics2D.Raycast(originTransform.position, dirToTarget, distToTarget, obstructionLayer))
                {
                    VisibleTarget = target;
                    break;
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 eyePosition = transform.position;

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(eyePosition, viewRadius);

        Vector3 leftBoundary = DirFromAngle(-viewAngle * 0.5f);
        Vector3 rightBoundary = DirFromAngle(viewAngle * 0.5f);

        Gizmos.color = CanSee ? Color.red : Color.yellow;
        Gizmos.DrawLine(eyePosition, eyePosition + leftBoundary * viewRadius);
        Gizmos.DrawLine(eyePosition, eyePosition + rightBoundary * viewRadius);

        if (CanSee && visibleTarget != null)
        {
            Gizmos.DrawLine(eyePosition, visibleTarget.position + Vector3.up * 1.0f);
        }
    }

    private Vector3 DirFromAngle(float angleInDegrees)
    {
        angleInDegrees += transform.eulerAngles.z;
        float facingDir = Mathf.Sin(transform.lossyScale.x);
        return new Vector3(Mathf.Cos(angleInDegrees * Mathf.Deg2Rad) * facingDir, Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0f);
    }
}
