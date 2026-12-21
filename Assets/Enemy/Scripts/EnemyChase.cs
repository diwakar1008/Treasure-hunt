using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    EnemyAI enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        enemy = GetComponent<EnemyAI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator ChasePlayerLogic()
    {
        while (enemy.PlayerTransform != null)
        {
            Vector2 currentPos = transform.position;
            Vector2 playerPos = enemy.PlayerTransform.position;

            Vector2 dirToPlayer = (playerPos - currentPos).normalized;
            enemy.FlipTowardsMovement(dirToPlayer);

            if (Vector2.Distance(currentPos, playerPos) > enemy.MinAttackDistance)
            {
                Vector3 nextPos = Vector2.MoveTowards(currentPos, playerPos, enemy.Data.ChaseSpeed * Time.deltaTime);
                nextPos.z = transform.position.z;
                transform.position = nextPos;
            }

            yield return null;
        }
    }
}
