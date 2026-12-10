using UnityEngine;

public class EnemyAttackRange : MonoBehaviour {
    [SerializeField] private Enemy enemy;
    [SerializeField] private string playerTag = "Player";

    private void Awake() {
        if (enemy == null) {
            enemy = GetComponentInParent<Enemy>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag(playerTag) && enemy != null) {
            enemy.SetPlayerInRange(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag(playerTag) && enemy != null) {
            enemy.SetPlayerInRange(false);
        }
    }
}