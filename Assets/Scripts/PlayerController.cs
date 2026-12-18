using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    [Header("Direction Sprites")]
    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite backSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        rb.linearVelocity = input.normalized * moveSpeed;

        if (input.sqrMagnitude > 0f)
        {
            UpdateSprite(input);
        }
    }

    private void UpdateSprite(Vector2 input)
    {
        Sprite sprite;

        if (Mathf.Abs(input.x) >= Mathf.Abs(input.y))
        {
            sprite = input.x < 0f ? leftSprite : rightSprite;
        }
        else
        {
            sprite = input.y < 0f ? frontSprite : backSprite;
        }

        if (sprite != null && spriteRenderer.sprite != sprite)
        {
            spriteRenderer.sprite = sprite;
        }
    }
}
