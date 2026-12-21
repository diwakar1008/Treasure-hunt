using UnityEngine;

public class EnemyPatrolState : BaseState
{
    Coroutine coroutine;
    EnemyPatrol patrol;
    public EnemyPatrolState(EnemyStateMachine stateMachine, EnemyAI enemy) : base(stateMachine, enemy)
    {
    }

    public override void Enter()
    {
        patrol = enemy.GetPatrolComponent();
        coroutine = patrol.StartCoroutine(patrol.PatrolLogic(enemy.Data.PatrolSpeed));
    }

    public override void Exit()
    {
        patrol.StopAllCoroutines();
        coroutine = null;
        patrol = null;
    }

    public override void FixedUpdate()
    {
        
    }

    public override void Update()
    {
        if (enemy.IsPlayerDetected())
        {
            stateMachine.ChangeState(enemy.ChaseState);
        }
    }
}
