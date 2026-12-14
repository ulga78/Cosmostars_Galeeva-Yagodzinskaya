using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PopupMessage : MonoBehaviour
{
    public TMP_Text messageText;
    public CanvasGroup canvasGroup;
    public float displayDuration = 2.4f;
    public float fadeDuration = 0.22f;

    private readonly Queue<string> messages = new Queue<string>();
    private Coroutine queueRoutine;

    private void Awake()
    {
        if (messageText == null)
            messageText = GetComponentInChildren<TMP_Text>();

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;
    }

    public void Enqueue(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        messages.Enqueue(message);
        if (queueRoutine == null)
            queueRoutine = StartCoroutine(PlayQueue());
    }

    public void Clear()
    {
        messages.Clear();
        if (queueRoutine != null)
            StopCoroutine(queueRoutine);
        queueRoutine = null;

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;
    }

    private IEnumerator PlayQueue()
    {
        while (messages.Count > 0)
        {
            string nextMessage = messages.Dequeue();
            if (messageText != null)
                messageText.text = nextMessage;

            yield return Fade(0f, 1f);
            yield return new WaitForSecondsRealtime(displayDuration);
            yield return Fade(1f, 0f);
        }

        queueRoutine = null;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (canvasGroup == null)
            yield break;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / Mathf.Max(0.01f, fadeDuration)));
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}
