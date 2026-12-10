using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;

    [Header("Animator State Names")]
    [SerializeField] private string punchStateName = "PlayerPunch";

    private Rigidbody2D rb;
    private Animator animator;
    private Health health;

    private Vector2 movement;
    private float originalScaleX;
    private bool isPunching;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        originalScaleX = transform.localScale.x;
    }

    private void Update() {
        if (health != null && health.IsDead) {
            movement = Vector2.zero;
            return;
        }

        if (isPunching) {
            if (UtilityFunctions.IsAnimationFinished(animator, punchStateName)) {
                isPunching = false;
                if (animator != null) animator.SetBool("IsPunching", false);
            }
            else {
                movement = Vector2.zero;
                return;
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) {
            isPunching = true;
            movement = Vector2.zero;
            if (animator != null) {
                animator.SetBool("IsWalking", false);
                animator.SetBool("IsPunching", true);
            }
            return;
        }

        float right = Keyboard.current != null ? Keyboard.current.dKey.value : 0f;
        float left = Keyboard.current != null ? Keyboard.current.aKey.value : 0f;
        float up = Keyboard.current != null ? Keyboard.current.wKey.value : 0f;
        float down = Keyboard.current != null ? Keyboard.current.sKey.value : 0f;

        movement = new Vector2(right - left, up - down).normalized;

        if (movement.x < 0) {
            transform.localScale = new Vector3(Mathf.Abs(originalScaleX), transform.localScale.y, transform.localScale.z);
        }
        else if (movement.x > 0) {
            transform.localScale = new Vector3(-Mathf.Abs(originalScaleX), transform.localScale.y, transform.localScale.z);
        }

        if (animator != null) {
            animator.SetBool("IsWalking", movement.sqrMagnitude > 0f);
        }
    }

    private void FixedUpdate() {
        if (rb != null) {
            rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
        }
    }
}