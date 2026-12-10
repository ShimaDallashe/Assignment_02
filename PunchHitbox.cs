using UnityEngine;

public class PunchHitbox : MonoBehaviour {
    [SerializeField] private int punchDamage = 50;
    [SerializeField] private string targetTag = "Enemy";

    private bool hasHitThisPunch;

    private void OnEnable() {
        hasHitThisPunch = false;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (hasHitThisPunch) return;

        if (other.CompareTag(targetTag)) {
            Health targetHealth = other.GetComponent<Health>();
            if (targetHealth != null) {
                targetHealth.TakeDamage(punchDamage);
                hasHitThisPunch = true;
            }
        }
    }
}