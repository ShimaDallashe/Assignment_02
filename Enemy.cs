using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour {
    [Header("Combat & Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int attackDamage = 30;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float maxHurtDuration = 0.6f;
    [SerializeField] private string playerTag = "Player";

    [Header("Animator State Names")]
    [SerializeField] private string punchStateName = "EnemyPunch";
    [SerializeField] private string hurtStateName = "EnemyHurt";
    [SerializeField] private string dieStateName = "EnemyDie";

    [Header("Bonus Blink Settings")]
    [SerializeField] private float blinkDuration = 1f;
    [SerializeField] private int blinkCount = 5;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer[] spriteRenderers;
    private Collider2D bodyCollider;

    private Transform playerTransform;
    private Health playerHealth;

    private Vector2 moveDirection;
    private float originalScaleX;
    private float hurtTimer;
    private bool playerInRange;
    private bool isAttacking;
    private bool isHurt;
    private bool isDead;

    private Coroutine attackCoroutine;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        bodyCollider = GetComponent<Collider2D>();
        originalScaleX = transform.localScale.x;
    }

    private void Start() {
        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null) {
            playerTransform = playerObj.transform;
            playerHealth = playerObj.GetComponent<Health>();
        }
    }

    private void Update() {
        if (isDead) {
            moveDirection = Vector2.zero;
            return;
        }

        if (isHurt) {
            moveDirection = Vector2.zero;
            hurtTimer += Time.deltaTime;
            if (UtilityFunctions.IsAnimationFinished(animator, hurtStateName) || hurtTimer >= maxHurtDuration) {
                isHurt = false;
                hurtTimer = 0f;
                if (animator != null) animator.SetBool("IsHurt", false);
            }
            return;
        }

        if (isAttacking) {
            moveDirection = Vector2.zero;
            return;
        }

        if (playerTransform == null || (playerHealth != null && playerHealth.IsDead)) {
            moveDirection = Vector2.zero;
            StopAttackCoroutine();
            return;
        }

        FacePlayer();

        if (playerInRange) {
            moveDirection = Vector2.zero;
            if (attackCoroutine == null) {
                attackCoroutine = StartCoroutine(AttackRoutine());
            }
        }
        else {
            StopAttackCoroutine();
            Vector2 direction = (playerTransform.position - transform.position).normalized;
            moveDirection = direction;
        }
    }

    private void FixedUpdate() {
        if (rb != null) {
            rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
        }
    }

    private void FacePlayer() {
        if (playerTransform == null) return;
        if (playerTransform.position.x < transform.position.x) {
            transform.localScale = new Vector3(Mathf.Abs(originalScaleX), transform.localScale.y, transform.localScale.z);
        }
        else if (playerTransform.position.x > transform.position.x) {
            transform.localScale = new Vector3(-Mathf.Abs(originalScaleX), transform.localScale.y, transform.localScale.z);
        }
    }

    public void SetPlayerInRange(bool inRange) {
        playerInRange = inRange;
        if (!playerInRange) {
            StopAttackCoroutine();
        }
    }

    private IEnumerator AttackRoutine() {
        while (playerInRange && !isDead && !isHurt) {
            isAttacking = true;
            if (animator != null) animator.SetBool("IsPunching", true);

            if (playerHealth != null && !playerHealth.IsDead) {
                playerHealth.TakeDamage(attackDamage);
            }

            yield return null;
            while (!UtilityFunctions.IsAnimationFinished(animator, punchStateName)) {
                yield return null;
            }

            isAttacking = false;
            if (animator != null) animator.SetBool("IsPunching", false);

            yield return new WaitForSeconds(attackCooldown);
        }

        attackCoroutine = null;
    }

    private void StopAttackCoroutine() {
        if (attackCoroutine != null) {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
        isAttacking = false;
        if (animator != null) animator.SetBool("IsPunching", false);
    }

    public void TakeHit() {
        if (isDead) return;

        StopAttackCoroutine();
        isHurt = true;
        hurtTimer = 0f;
        if (animator != null) {
            animator.SetBool("IsHurt", true);
        }
    }

    public void Die() {
        if (isDead) return;

        isDead = true;
        isHurt = false;
        StopAttackCoroutine();

        if (bodyCollider != null) bodyCollider.enabled = false;

        if (animator != null) {
            animator.SetBool("IsHurt", false);
            animator.SetBool("IsDead", true);
        }

        StartCoroutine(BlinkAndDisappearRoutine());
    }

    private IEnumerator BlinkAndDisappearRoutine() {
        yield return null;
        while (!UtilityFunctions.IsAnimationFinished(animator, dieStateName)) {
            yield return null;
        }

        float interval = blinkDuration / (blinkCount * 2f);
        for (int i = 0; i < blinkCount; i++) {
            foreach (SpriteRenderer sr in spriteRenderers) {
                if (sr != null) sr.enabled = false;
            }
            yield return new WaitForSeconds(interval);

            foreach (SpriteRenderer sr in spriteRenderers) {
                if (sr != null) sr.enabled = true;
            }
            yield return new WaitForSeconds(interval);
        }

        Destroy(gameObject);
    }
}