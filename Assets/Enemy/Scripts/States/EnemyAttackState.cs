using UnityEngine;

public class EnemyAttackState : BaseState
{
    Coroutine coroutine;
    EnemyAttack attack;
    public EnemyAttackState(EnemyStateMachine stateMachine, EnemyAI enemy) : base(stateMachine, enemy)
    {
    }

    public override void Enter()
    {
        attack = enemy.GetEnemyAttackComponent();
        coroutine = attack.StartCoroutine(attack.AttackRoutine());
    }

    public override void Exit()
    {
        attack.StopAllCoroutines();
        coroutine = null;
        attack = null;
    }

    public override void FixedUpdate()
    {
        
    }

    public override void Update()
    {
        
    }
}
