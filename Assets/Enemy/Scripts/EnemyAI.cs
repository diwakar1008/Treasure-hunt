using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    //STATE MACHINE
    EnemyStateMachine stateMachine;
    public EnemyChaseState ChaseState { get; private set; }
    public EnemyAttackState AttackState { get; private set; }
    public EnemyPatrolState PatrolState { get; private set; }

    [Header("ENEMY DATA")]
    [SerializeField] EnemyData data;
    public EnemyData Data => data;

    [Header("PLAYER DETECTION SETTINGS")]
    [SerializeField] float minAttackDistance;
    public float MinAttackDistance => minAttackDistance;

    //COMPONENTS
    EnemyAttack attackComponent;
    EnemyChase chaseComponent;
    EnemyPatrol patrolComponent;
    FieldOfView fov;
    Transform playerTransform;

    public Transform PlayerTransform => playerTransform;

    bool isFacingRight = true;
    private void Awake()
    {
        InitializeStateMachine();

        attackComponent = GetComponent<EnemyAttack>();
        chaseComponent = GetComponent<EnemyChase>();
        patrolComponent = GetComponent<EnemyPatrol>();
        fov = GetComponent<FieldOfView>();
    }
    private void Start()
    {
        stateMachine.Initialize(PatrolState);
    }
    void InitializeStateMachine()
    {
        stateMachine = new EnemyStateMachine();
        ChaseState = new EnemyChaseState(stateMachine, this);
        AttackState = new EnemyAttackState(stateMachine, this);
        PatrolState = new EnemyPatrolState(stateMachine, this);
    }
    public void ChangeState(BaseState newState)
    {
        stateMachine?.ChangeState(newState);
    }
    private void Update()
    {
        stateMachine.CurrentState?.Update();

        /*if (isFacingRight && transform.position.x < 0)
        {
            Flip();
        }
        else if (!isFacingRight && transform.position.x > 0)
        {
            Flip();
        }*/
    }

    private void FixedUpdate()
    {
        stateMachine.CurrentState?.FixedUpdate();
    }
    public void Flip()
    {
        /*if (isClimbing || isDashing || isHanging || isDead) return;*/
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }
    public void FlipTowardsMovement(Vector2 velocity)
    {
        if (velocity.x > 0.1f && !isFacingRight)
        {
            Flip();
        }
        else if (velocity.x < -0.1f && isFacingRight)
        {
            Flip();
        }
    }
    public EnemyAttack GetEnemyAttackComponent()
    {
        return attackComponent;
    }
    public EnemyChase GetEnemyChaseComponent()
    {
        return chaseComponent;
    }

    public EnemyPatrol GetPatrolComponent()
    {
        return patrolComponent;
    }

    public FieldOfView GetFieldOfView()
    {
        return fov;
    }

    public bool IsPlayerDetected()
    {
        if (fov.CanSee)
        {
            playerTransform = fov.VisibleTarget;
            return true;
        }

        return false;
    }

    public float DistanceFromPlayer()
    {
        return Vector3.Distance(transform.position, playerTransform.position);
    }

    private void OnDrawGizmosSelected()
    {

        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, transform.right * minAttackDistance);
    }
}
