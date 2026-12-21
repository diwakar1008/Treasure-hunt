using System.Collections;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    Animator anim;
    EnemyAI enemy;

    private void Awake()
    {
        enemy = GetComponent<EnemyAI>();
        anim = GetComponentInChildren<Animator>();
    }

    public IEnumerator AttackRoutine()
    {
        while (enemy.DistanceFromPlayer() < enemy.MinAttackDistance)
        {
            anim.Play(AttackHash, 0, 0f);

            yield return new WaitForSeconds(enemy.Data.AttackInterval);
        }
        //Debug.Log("Loop exited");
        enemy.ChangeState(enemy.ChaseState);
    }
}
