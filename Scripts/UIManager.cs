using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject gameplayRoot;
    public GameObject victoryRoot;
    public GameObject incompleteRoot;
    public GameObject gameOverRoot;

    public TMP_Text timerText;
    public TMP_Text collectedText;
    public TMP_Text inventoryText;
    public Image[] lifeIndicators;
    public PopupMessage popupMessage;
    public CanvasGroup damageFlash;

    public TMP_Text victoryLabel;
    public TMP_Text victoryHeading;
    public TMP_Text victoryBody;
    public TMP_Text victoryCaption;

    public TMP_Text incompleteLabel;
    public TMP_Text incompleteHeading;
    public TMP_Text incompleteBody;

    public TMP_Text gameOverLabel;
    public TMP_Text gameOverHeading;
    public TMP_Text gameOverBody;
    public TMP_Text gameOverReason;
    public TMP_Text gameOverImpact;

    public Button[] restartButtons;

    private Coroutine flashRoutine;

    public void Bind(GameManager manager)
    {
        gameManager = manager;
        if (restartButtons == null)
            return;

        for (int i = 0; i < restartButtons.Length; i++)
        {
            if (restartButtons[i] == null)
                continue;

            restartButtons[i].onClick.RemoveListener(RestartGame);
            restartButtons[i].onClick.AddListener(RestartGame);
        }
    }

    public void SetTimer(float secondsRemaining)
    {
        if (timerText == null)
            return;

        int totalSeconds = Mathf.CeilToInt(Mathf.Max(0f, secondsRemaining));
        timerText.text = (totalSeconds / 60).ToString("00") + ":" + (totalSeconds % 60).ToString("00");
    }

    public void SetCollected(int count, int total)
{
    if (collectedText != null)
        collectedText.text = "COLLECTED: " + count + " / " + total;
}

public void SetInventory(string items)
{
    if (inventoryText != null)
    {
        inventoryText.text = string.IsNullOrEmpty(items)
            ? "ИНВЕНТАРЬ: пока пусто"
            : "ИНВЕНТАРЬ: " + items;
    }
}


    public void SetLives(int current, int maximum)
    {
        if (lifeIndicators == null)
            return;

        for (int i = 0; i < lifeIndicators.Length; i++)
        {
            if (lifeIndicators[i] == null)
                continue;

            lifeIndicators[i].enabled = i < maximum;
            lifeIndicators[i].color = i < current
                ? new Color(1f, 0.31f, 0.24f, 1f)
                : new Color(0.26f, 0.31f, 0.39f, 0.85f);
        }
    }

    public void ShowPopup(string message)
    {
        if (popupMessage != null)
            popupMessage.Enqueue(message);
    }

    public void ShowDamageFlash()
    {
        if (damageFlash == null)
            return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashDamage());
    }

    public void ShowVictory()
    {
        if (victoryLabel != null) victoryLabel.text = GameMessages.VictoryLabel;
        if (victoryHeading != null) victoryHeading.text = GameMessages.VictoryHeading;
        if (victoryBody != null) victoryBody.text = GameMessages.VictoryBody;
        if (victoryCaption != null) victoryCaption.text = GameMessages.VictoryCaption;
        ShowOnly(victoryRoot);
    }

    public void ShowIncomplete()
    {
        if (incompleteLabel != null) incompleteLabel.text = GameMessages.IncompleteLabel;
        if (incompleteHeading != null) incompleteHeading.text = GameMessages.IncompleteHeading;
        if (incompleteBody != null) incompleteBody.text = GameMessages.IncompleteBody;
        ShowOnly(incompleteRoot);
    }

    public void ShowGameOver(GameOverReason reason, string impactMessage)
    {
        if (gameOverLabel != null) gameOverLabel.text = GameMessages.GameOverLabel;
        if (gameOverHeading != null) gameOverHeading.text = GameMessages.GameOverLabel;
        if (gameOverBody != null) gameOverBody.text = GameMessages.GameOverBody;
        if (gameOverReason != null)
            gameOverReason.text = reason == GameOverReason.TimeExpired ? GameMessages.TimeExpiredReason : GameMessages.NoLivesReason;
        if (gameOverImpact != null)
            gameOverImpact.text = impactMessage;

        ShowOnly(gameOverRoot);
    }

    public void RestartGame()
    {
        if (gameManager != null)
            gameManager.RestartGame();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ShowOnly(GameObject result)
    {
        if (gameplayRoot != null) gameplayRoot.SetActive(false);
        if (victoryRoot != null) victoryRoot.SetActive(result == victoryRoot);
        if (incompleteRoot != null) incompleteRoot.SetActive(result == incompleteRoot);
        if (gameOverRoot != null) gameOverRoot.SetActive(result == gameOverRoot);
        if (popupMessage != null) popupMessage.Clear();
    }

    private System.Collections.IEnumerator FlashDamage()
    {
        damageFlash.alpha = 0.34f;
        float elapsed = 0f;
        const float duration = 0.28f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            damageFlash.alpha = Mathf.Lerp(0.34f, 0f, elapsed / duration);
            yield return null;
        }

        damageFlash.alpha = 0f;
        flashRoutine = null;
    }
}
