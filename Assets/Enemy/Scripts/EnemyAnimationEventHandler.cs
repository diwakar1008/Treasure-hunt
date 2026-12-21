using UnityEngine;

public class EnemyAnimationEventHandler : MonoBehaviour
{
    [SerializeField] private Transform attackPoint; 
    [SerializeField] private float attackRadius = 0.8f;
    [SerializeField] private LayerMask playerLayer;

    // Update is called once per frame
    public void AttackHitFrame()
    {
        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint.position, attackRadius, playerLayer);

        if (hitPlayer != null)
        {
            Debug.Log("Player was attacked");
            //TO:DO Player TakeDamage Logic here
            //hitPlayer.GetComponent<PlayerHealth>();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 hitOrigin = attackPoint != null ? attackPoint.position : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(hitOrigin, attackRadius);
    }
}
