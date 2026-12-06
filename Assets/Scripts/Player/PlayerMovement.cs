using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputHandler))]
public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 5f;

    public Vector2 FacingDirection { get; private set; } = Vector2.down;
    public bool CanMove { get; set; } = true;

    private Rigidbody2D rb;
    private PlayerInputHandler input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();
    }

    void Update()
    {
        if (!CanMove) return;

        // Só permite atualização após o player apertar algum botão de movimento
        if (input.MoveInput.sqrMagnitude > 0.01f)
            FacingDirection = input.MoveInput.normalized;
    }

    private void FixedUpdate()
    {
        if (!CanMove) return;

        rb.linearVelocity = input.MoveInput.normalized * moveSpeed;
    }
}
