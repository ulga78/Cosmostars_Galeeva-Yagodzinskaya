using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameOverReason
{
    TimeExpired,
    NoLives
}

public class GameManager : MonoBehaviour
{
    [Header("Game Rules")]
    public float startingTimeSeconds = 60f;
    public int startingLives = 3;
    public int requiredCollectibles = 10;

    [Header("Scene References")]
    public PlayerController player;
    public UIManager uiManager;
    public AudioManager audioManager;
    public Collider[] gameplayTriggerColliders = new Collider[0];

    private readonly HashSet<string> collectedIds = new HashSet<string>();
    private readonly List<string> collectedItemNames = new List<string>();
    private float timeRemaining;
    private int livesRemaining;
    private int deadlineHits;
    private bool showedFiveCollected;
    private bool showedAllCollected;
    private bool showedFifteenSeconds;
    private bool showedFiveSeconds;
    private bool showedOneLife;

    public bool IsPlaying { get; private set; }
    public int CollectedCount { get { return collectedIds.Count; } }
    public int LivesRemaining { get { return livesRemaining; } }
    public float TimeRemaining { get { return timeRemaining; } }

    private void Awake()
    {
        timeRemaining = startingTimeSeconds;
        livesRemaining = startingLives;
        IsPlaying = true;
    }

    private void Start()
    {
        if (player != null)
            player.AssignGameManager(this);

        if (uiManager != null)
        {
            uiManager.Bind(this);
            uiManager.SetTimer(timeRemaining);
            uiManager.SetCollected(CollectedCount, requiredCollectibles);
            uiManager.SetInventory(string.Join(" • ", collectedItemNames.ToArray()));
            uiManager.SetLives(livesRemaining, startingLives);
        }
    }

    private void Update()
    {
        if (!IsPlaying)
            return;

        float previousTime = timeRemaining;
        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);

        if (uiManager != null)
            uiManager.SetTimer(timeRemaining);

        CheckTimeMessages(previousTime, timeRemaining);

        if (timeRemaining <= 0f)
            FinishGameOver(GameOverReason.TimeExpired, string.Empty);
    }

    public void TryCollect(Collectible collectible)
    {
        if (!IsPlaying || collectible == null || string.IsNullOrEmpty(collectible.Id))
            return;

        if (!collectedIds.Add(collectible.Id))
            return;

        collectible.MarkCollected();
        string itemName = string.IsNullOrEmpty(collectible.displayName)
            ? collectible.Id
            : collectible.displayName;

        collectedItemNames.Add(itemName);

        if (uiManager != null)
        {
            uiManager.SetCollected(CollectedCount, requiredCollectibles);
            uiManager.SetInventory(string.Join(" • ", collectedItemNames.ToArray()));
            uiManager.ShowPopup(collectible.Message);
        }

        if (audioManager != null)
            audioManager.PlayPickup();

        if (CollectedCount == 5 && !showedFiveCollected)
        {
            showedFiveCollected = true;
            ShowProgressMessage(GameMessages.HalfCollected);
        }

        if (CollectedCount >= requiredCollectibles && !showedAllCollected)
        {
            showedAllCollected = true;
            ShowProgressMessage(GameMessages.AllCollected);
        }
    }

    public void TryTakeDeadline(DeadlineController cube)
    {
        if (!IsPlaying || cube == null || !cube.TryConsume())
            return;

        deadlineHits++;
        livesRemaining = Mathf.Max(0, livesRemaining - 1);
        int messageIndex = Mathf.Clamp(deadlineHits - 1, 0, GameMessages.DeadlineHits.Length - 1);
        string hitMessage = GameMessages.DeadlineHits[messageIndex];

        if (uiManager != null)
        {
            uiManager.SetLives(livesRemaining, startingLives);
            uiManager.ShowDamageFlash();
            uiManager.ShowPopup(hitMessage);
        }

        if (audioManager != null)
            audioManager.PlayHit();

        if (livesRemaining <= 0)
        {
            FinishGameOver(GameOverReason.NoLives, hitMessage);
            return;
        }

        if (livesRemaining == 1 && !showedOneLife)
        {
            showedOneLife = true;
            ShowProgressMessage(GameMessages.OneLife);
        }
    }

    public void TryReachExit()
    {
        if (!IsPlaying)
            return;

        if (timeRemaining <= 0f)
        {
            FinishGameOver(GameOverReason.TimeExpired, string.Empty);
            return;
        }

        if (livesRemaining <= 0)
        {
            FinishGameOver(GameOverReason.NoLives, string.Empty);
            return;
        }

        IsPlaying = false;
        DisableGameplay();

        if (player != null)
            player.SetMovementEnabled(false);

        if (uiManager != null)
        {
            if (CollectedCount >= requiredCollectibles)
                uiManager.ShowVictory();
            else
                uiManager.ShowIncomplete();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void CheckTimeMessages(float previousTime, float currentTime)
    {
        if (!showedFifteenSeconds && previousTime > 15f && currentTime <= 15f)
        {
            showedFifteenSeconds = true;
            ShowProgressMessage(GameMessages.FifteenSeconds);
        }

        if (!showedFiveSeconds && previousTime > 5f && currentTime <= 5f)
        {
            showedFiveSeconds = true;
            ShowProgressMessage(GameMessages.FiveSeconds);
        }
    }

    private void ShowProgressMessage(string message)
    {
        if (uiManager != null)
            uiManager.ShowPopup(message);
    }

    private void FinishGameOver(GameOverReason reason, string impactMessage)
    {
        if (!IsPlaying)
            return;

        IsPlaying = false;
        DisableGameplay();

        if (player != null)
            player.SetMovementEnabled(false);

        if (uiManager != null)
            uiManager.ShowGameOver(reason, impactMessage);
    }

    private void DisableGameplay()
    {
        for (int i = 0; i < gameplayTriggerColliders.Length; i++)
        {
            if (gameplayTriggerColliders[i] != null)
                gameplayTriggerColliders[i].enabled = false;
        }
    }
}
