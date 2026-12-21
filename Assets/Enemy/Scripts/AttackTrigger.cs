using UnityEngine;

public class AttackTrigger : MonoBehaviour
{
    EnemyAttack enemyAttack;

    private void Awake()
    {
        enemyAttack = GetComponentInParent<EnemyAttack>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has been attacked!!");
        }
    }
}
