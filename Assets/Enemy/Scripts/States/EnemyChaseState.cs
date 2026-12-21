using UnityEngine;

public class EnemyChaseState : BaseState
{
    Coroutine coroutine;
    EnemyChase chase;
    public EnemyChaseState(EnemyStateMachine stateMachine, EnemyAI enemy) : base(stateMachine, enemy)
    {
    }

    public override void Enter()
    {
        chase = enemy.GetEnemyChaseComponent();
        coroutine = chase.StartCoroutine(chase.ChasePlayerLogic());
    }

    public override void Exit()
    {
        chase.StopAllCoroutines();
        coroutine = null;
        chase = null;
    }

    public override void FixedUpdate()
    {
        
    }

    public override void Update()
    {
        if (enemy.DistanceFromPlayer() < enemy.MinAttackDistance)
        {
            stateMachine.ChangeState(enemy.AttackState);
        }
    }
}
