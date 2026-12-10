using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour {
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private Slider healthSlider;
    private Image fillImage;
    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;

    private Enemy enemyScript;

    private void Awake() {
        currentHealth = maxHealth;
        enemyScript = GetComponent<Enemy>();
        UpdateHealthBar();
    }

    public void SetHealthSlider(Slider slider) {
        healthSlider = slider;
        UpdateHealthBar();
    }

    private void UpdateHealthBar() {
        if (healthSlider != null) {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;

            if (fillImage == null && healthSlider.fillRect != null) {
                fillImage = healthSlider.fillRect.GetComponent<Image>();
            }

            if (fillImage != null) {
                fillImage.color = Color.Lerp(Color.red, Color.green, (float)currentHealth / maxHealth);
            }
        }
    }

    public void TakeDamage(int damageAmount) {
        if (IsDead || damageAmount <= 0) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        currentHealth -= damageAmount;
        if (currentHealth < 0) {
            currentHealth = 0;
        }

        UpdateHealthBar();
        Debug.Log($"{gameObject.name} health changed to: {currentHealth}");

        if (currentHealth == 0) {
            if (enemyScript != null) {
                enemyScript.Die();
            }

            if (GameManager.Instance != null) {
                GameManager.Instance.OnCharacterDied(gameObject);
            }
        }
        else {
            if (enemyScript != null) {
                enemyScript.TakeHit();
            }
        }
    }
}