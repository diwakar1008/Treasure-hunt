using System.Collections.Generic;
using UnityEngine;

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
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float platformerGravityScale = 2f;

    [Header("Jump")]
    [SerializeField] private bool canJump = true;
    [SerializeField] private float jumpVelocity = 8f;
    [SerializeField] private float topDownJumpDuration = 0.6f;
    [SerializeField] private float groundCheckDistance = 0.15f;
    [SerializeField] private LayerMask groundLayerMask;

    [Header("Input")]
    [SerializeField] private Controls controls;
    [SerializeField] private float actionCooldown = 0.2f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private HashSet<int> animatorParameters;

    private Vector2 moveInput;
    private bool isGrounded = true;
    private bool isJumping;
    private float jumpTimer;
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

        if (groundLayerMask.value == 0)
        {
            groundLayerMask = Physics2D.DefaultRaycastLayers;
        }

        CacheAnimatorParameters();
        ApplyMovementMode();
        ApplyVariantController();
        currentHealth = maxHealth;

        if (controls == null)
        {
            controls = ScriptableObject.CreateInstance<Controls>();
        }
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

        if (Input.GetKey(controls.moveLeft)) moveInput.x -= 1f;
        if (Input.GetKey(controls.moveRight)) moveInput.x += 1f;
        if (Input.GetKey(controls.moveDown)) moveInput.y -= 1f;
        if (Input.GetKey(controls.moveUp)) moveInput.y += 1f;

        if (movementMode == PlayerMovementMode.Platformer)
        {
            moveInput.y = 0f;
        }

        UpdateFacing(moveInput.x);
        HandleActionInput();
        UpdateJumpTimer();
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
            CheckGrounded();

            if (isJumping && isGrounded)
            {
                isJumping = false;
            }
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

    private void HandleActionInput()
    {
        if (Time.time < nextActionTime)
        {
            return;
        }

        if (Input.GetKeyDown(controls.attack))
        {
            PlayAttack();
        }
        else if (Input.GetKeyDown(controls.axe))
        {
            PlayAxe();
        }
        else if (canJump && Input.GetKeyDown(controls.jump))
        {
            TryJump();
        }
    }

    private void TryJump()
    {
        if (movementMode == PlayerMovementMode.Platformer)
        {
            if (!isGrounded)
            {
                return;
            }

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpVelocity);
            isGrounded = false;
            isJumping = true;
            jumpTimer = 0f;
        }
        else if (!isJumping)
        {
            isJumping = true;
            jumpTimer = 0f;
        }
    }

    private void UpdateJumpTimer()
    {
        if (!isJumping || movementMode != PlayerMovementMode.TopDown)
        {
            return;
        }

        jumpTimer += Time.deltaTime;

        if (jumpTimer >= topDownJumpDuration)
        {
            isJumping = false;
        }
    }

    private void UpdateLocomotionParameter()
    {
        int locomotion = 0;

        if (isJumping || (movementMode == PlayerMovementMode.Platformer && !isGrounded))
        {
            locomotion = 3;
        }
        else if (moveInput.sqrMagnitude > 0.001f)
        {
            locomotion = IsRunning ? 2 : 1;
        }

        SetAnimatorFloat(LocomotionHash, locomotion);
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

    private void CheckGrounded()
    {
        if (movementMode != PlayerMovementMode.Platformer)
        {
            isGrounded = true;
            return;
        }

        Vector2 origin = rb.position + Vector2.up * 0.05f;
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundCheckDistance + 0.05f, groundLayerMask);
        isGrounded = hit.collider != null && rb.linearVelocity.y <= 0.1f;
    }

    private float CurrentSpeed()
    {
        return IsRunning ? runSpeed : walkSpeed;
    }

    private bool IsRunning =>
        controls != null
        && Input.GetKey(controls.run)
        && !Input.GetKey(controls.walk);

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
