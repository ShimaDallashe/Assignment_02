using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    [Header("Enemy Spawning")]
    [SerializeField] private GameObject normalEnemyPrefab;
    [SerializeField] private GameObject strongEnemyPrefab;
    [SerializeField] private Transform enemySpawnPoint;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Slider enemyHealthSlider;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string enemyTag = "Enemy";

    private bool isGameOver;
    private Coroutine messageCoroutine;

    public bool IsGameOver => isGameOver;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        }
        else {
            Destroy(gameObject);
        }
    }

    private void Start() {
        SpawnRandomEnemy();
    }

    private void SpawnRandomEnemy() {
        if (normalEnemyPrefab == null || strongEnemyPrefab == null || enemySpawnPoint == null) return;

        int randomChoice = Random.Range(0, 2);
        bool isStrongEnemy = (randomChoice == 1);
        GameObject prefabToSpawn = isStrongEnemy ? strongEnemyPrefab : normalEnemyPrefab;

        GameObject spawnedEnemy = Instantiate(prefabToSpawn, enemySpawnPoint.position, Quaternion.identity);
        Health enemyHealth = spawnedEnemy.GetComponent<Health>();
        if (enemyHealth != null && enemyHealthSlider != null) {
            enemyHealth.SetHealthSlider(enemyHealthSlider);
        }

        if (isStrongEnemy) {
            ShowTemporaryMessage("Strong Dragon! Be Careful!", Color.yellow, 2.5f);
        }
        else {
            ShowTemporaryMessage("Fight! Defeat the Dragon!", Color.white, 2.5f);
        }
    }

    private void ShowTemporaryMessage(string message, Color textColor, float duration) {
        if (resultText == null) return;

        if (messageCoroutine != null) {
            StopCoroutine(messageCoroutine);
        }
        messageCoroutine = StartCoroutine(TemporaryMessageRoutine(message, textColor, duration));
    }

    private IEnumerator TemporaryMessageRoutine(string message, Color textColor, float duration) {
        resultText.text = message;
        resultText.color = textColor;
        resultText.gameObject.SetActive(true);

        yield return new WaitForSeconds(duration);

        if (!isGameOver) {
            resultText.gameObject.SetActive(false);
        }
        messageCoroutine = null;
    }

    public void OnCharacterDied(GameObject deadCharacter) {
        if (isGameOver || deadCharacter == null) return;

        if (deadCharacter.CompareTag(enemyTag)) {
            isGameOver = true;
            ShowResult("You Won", Color.green);
        }
        else if (deadCharacter.CompareTag(playerTag)) {
            isGameOver = true;
            ShowResult("You Lose", Color.red);
        }
    }

    private void ShowResult(string message, Color textColor) {
        if (messageCoroutine != null) {
            StopCoroutine(messageCoroutine);
            messageCoroutine = null;
        }

        if (resultText != null) {
            resultText.text = message;
            resultText.color = textColor;
            resultText.gameObject.SetActive(true);
        }
    }
}