using UnityEngine;

public class EnemyStateMachine
{
    public BaseState CurrentState { get; private set; }

    public void Initialize(BaseState initialState)
    {
        CurrentState = initialState;
        CurrentState.Enter();
    }
    public void ChangeState(BaseState newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}

public abstract class BaseState
{
    protected EnemyStateMachine stateMachine;
    protected EnemyAI enemy;

    public BaseState(EnemyStateMachine stateMachine, EnemyAI enemy)
    {
        this.stateMachine = stateMachine;
        this.enemy = enemy;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void Exit();
}