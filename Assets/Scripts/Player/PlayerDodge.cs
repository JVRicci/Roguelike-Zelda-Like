using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputHandler), typeof(PlayerMovement))]
public class PlayerDodge : MonoBehaviour
{
    [SerializeField] private float dodgeSpeed = 12f;
    [SerializeField] private float dodgeDuration = 0.22f;
    [SerializeField] private float dodgeCooldown = 0.35f;
    [SerializeField] private float staminaCost = 25f;

    public bool isDodging { get; private set; }

    public Action OnDodgeStarted;
    public Action OnDodgeEnded;

    private Rigidbody2D rb;
    private PlayerInputHandler input;
    private PlayerMovement movement;
    private Stamina stamina;
    private Health health;

    private Vector2 dodgeDirection;
    private float dodgeTimer;
    private float cooldownTimer;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();
        movement = GetComponent<PlayerMovement>();
        stamina = GetComponent<Stamina>();
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        input.OnDodgePressed += TryStartDodge;
    }

    private void OnDisable()
    {
        input.OnDodgePressed -= TryStartDodge;

        if (isDodging)
            EndDodge();
    }

    private void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        if (!isDodging) return;

        dodgeTimer -= Time.deltaTime;

        if (dodgeTimer <= 0f) EndDodge();
    }

    private void FixedUpdate()
    {
        if (!isDodging) return;

        rb.linearVelocity = dodgeDirection * dodgeSpeed;
    }

    private void TryStartDodge()
    {
        if (isDodging || cooldownTimer > 0f) return;
        if (stamina != null && !stamina.TryConsume(staminaCost)) return;

        // Rola na direção que está apertando, ou para onde está olhando se estiver parado
        dodgeDirection = input.MoveInput.sqrMagnitude > 0.01f
            ? input.MoveInput.normalized
            : movement.FacingDirection;

        isDodging = true;
        dodgeTimer = dodgeDuration;
        movement.CanMove = false;

        if (health != null)
            health.IsInvulnerable = true;

        OnDodgeStarted?.Invoke();
    }

    private void EndDodge()
    {
        isDodging = false;
        cooldownTimer = dodgeCooldown;
        movement.CanMove = true;
        rb.linearVelocity = Vector2.zero;

        if (health != null) health.IsInvulnerable = false;

        OnDodgeEnded?.Invoke();
    }
}