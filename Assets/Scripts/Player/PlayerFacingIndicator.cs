using UnityEngine;

// Classe destinada rotacionar o player
public class PlayerFacingIndicator : MonoBehaviour
{
    [SerializeField] private float distance = 0.6f;

    private PlayerMovement movement;

    private void Awake()
    {
        movement = GetComponentInParent<PlayerMovement>();
    }

    private void LateUpdate()
    {
        if (movement == null) return;

        transform.localPosition = movement.FacingDirection * distance;
    }
}
