using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum HumanCharacterVariant
{
    Base,
    Bowlhair,
    Curlyhair,
    Longhair,
    Mophair,
    Shorthair,
    Spikeyhair,
    Tools
}

public enum PlayerMovementMode
{
    TopDown,
    Platformer
}

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    private static readonly int LocomotionHash = Animator.StringToHash("Locomotion");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int AxeHash = Animator.StringToHash("Axe");
    private static readonly int HurtHash = Animator.StringToHash("Hurt");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

    [Header("Character")]
    [SerializeField] private HumanCharacterVariant characterVariant = HumanCharacterVariant.Base;
    [SerializeField] private RuntimeAnimatorController[] variantControllers;

    [Header("Movement")]
    [SerializeField] private PlayerMovementMode movementMode = PlayerMovementMode.TopDown;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float platformerGravityScale = 2f;

    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private Key moveUpKey = Key.W;
    [SerializeField] private Key moveDownKey = Key.S;
    [SerializeField] private Key moveLeftKey = Key.A;
    [SerializeField] private Key moveRightKey = Key.D;
    [SerializeField] private float actionCooldown = 0.2f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private HashSet<int> animatorParameters;

    private Vector2 moveInput;
    private InputAction moveAction;
    private bool isDead;
    private int currentHealth;
    private float nextActionTime;

    public bool IsDead => isDead;
    public int Health => currentHealth;
    public HumanCharacterVariant CharacterVariant => characterVariant;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        CacheAnimatorParameters();
        ApplyMovementMode();
        ApplyVariantController();
        currentHealth = maxHealth;
        CacheMoveAction();
    }

    private void OnEnable()
    {
        if (moveAction != null)
        {
            moveAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.Disable();
        }
    }

    private void CacheMoveAction()
    {
        InputActionMap actionMap = inputActions != null ? inputActions.FindActionMap("Normal") : null;
        moveAction = actionMap != null ? actionMap.FindAction("Move") : null;
    }

    private void OnValidate()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        CacheAnimatorParameters();
        ApplyVariantController();
        ApplyMovementMode();
    }

    private void Update()
    {
        if (isDead)
        {
            SetAnimatorBool(IsDeadHash, true);
            return;
        }

        moveInput = Vector2.zero;

        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }
        else
        {
            if (IsKeyPressed(moveLeftKey)) moveInput.x -= 1f;
            if (IsKeyPressed(moveRightKey)) moveInput.x += 1f;
            if (IsKeyPressed(moveDownKey)) moveInput.y -= 1f;
            if (IsKeyPressed(moveUpKey)) moveInput.y += 1f;
        }

        if (movementMode == PlayerMovementMode.Platformer)
        {
            moveInput.y = 0f;
        }

        UpdateFacing(moveInput.x);
        UpdateLocomotionParameter();
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (movementMode == PlayerMovementMode.TopDown)
        {
            Vector2 targetVelocity = moveInput.normalized * CurrentSpeed();
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        }
        else
        {
            float targetX = moveInput.x * CurrentSpeed();
            float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetX, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }
    }

    public void SetVariantControllers(RuntimeAnimatorController[] controllers)
    {
        if (controllers == null)
        {
            return;
        }

        int count = System.Enum.GetNames(typeof(HumanCharacterVariant)).Length;
        variantControllers = new RuntimeAnimatorController[count];

        for (int i = 0; i < count; i++)
        {
            variantControllers[i] = i < controllers.Length ? controllers[i] : null;
        }

        ApplyVariantController();
    }

    public void SetCharacterVariant(HumanCharacterVariant variant)
    {
        characterVariant = variant;
        ApplyVariantController();
    }

    public void PlayAttack()
    {
        if (isDead)
        {
            return;
        }

        TriggerAction(AttackHash);
    }

    public void PlayAxe()
    {
        if (isDead)
        {
            return;
        }

        TriggerAction(AxeHash);
    }

    public void PlayHurt()
    {
        if (isDead)
        {
            return;
        }

        SetAnimatorTrigger(HurtHash);
    }

    public void TakeDamage(int damage = 1)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        else
        {
            PlayHurt();
        }
    }

    public void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        currentHealth = 0;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        SetAnimatorBool(IsDeadHash, true);
    }

    public void Revive()
    {
        if (!isDead)
        {
            return;
        }

        isDead = false;
        currentHealth = maxHealth;
        rb.bodyType = RigidbodyType2D.Dynamic;
        ApplyMovementMode();
        SetAnimatorBool(IsDeadHash, false);
    }

    public void Heal(int amount)
    {
        if (isDead)
        {
            return;
        }

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    private void UpdateLocomotionParameter()
    {
        SetAnimatorFloat(LocomotionHash, moveInput.sqrMagnitude > 0.001f ? 1f : 0f);
    }

    private void UpdateFacing(float horizontalInput)
    {
        if (horizontalInput < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (horizontalInput > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
    }

    private float CurrentSpeed()
    {
        return walkSpeed;
    }

    private static bool IsKeyPressed(Key key)
    {
        var keyboard = Keyboard.current;
        return keyboard != null && key != default && keyboard[key].isPressed;
    }

    private void TriggerAction(int parameterHash)
    {
        nextActionTime = Time.time + actionCooldown;
        SetAnimatorTrigger(parameterHash);
    }

    private void ApplyVariantController()
    {
        if (animator == null || variantControllers == null)
        {
            return;
        }

        int index = (int)characterVariant;

        if (index >= 0 && index < variantControllers.Length && variantControllers[index] != null)
        {
            animator.runtimeAnimatorController = variantControllers[index];
            CacheAnimatorParameters();
        }
    }

    private void ApplyMovementMode()
    {
        if (rb == null)
        {
            return;
        }

        rb.gravityScale = movementMode == PlayerMovementMode.Platformer ? platformerGravityScale : 0f;
    }

    private void CacheAnimatorParameters()
    {
        animatorParameters = new HashSet<int>();

        if (animator == null)
        {
            return;
        }

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            animatorParameters.Add(parameter.nameHash);
        }
    }

    private bool HasParameter(int parameterHash)
    {
        return animatorParameters != null && animatorParameters.Contains(parameterHash);
    }

    private void SetAnimatorFloat(int parameterHash, float value)
    {
        if (HasParameter(parameterHash))
        {
            animator.SetFloat(parameterHash, value);
        }
    }

    private void SetAnimatorTrigger(int parameterHash)
    {
        if (HasParameter(parameterHash))
        {
            animator.SetTrigger(parameterHash);
        }
    }

    private void SetAnimatorBool(int parameterHash, bool value)
    {
        if (HasParameter(parameterHash))
        {
            animator.SetBool(parameterHash, value);
        }
    }
}
