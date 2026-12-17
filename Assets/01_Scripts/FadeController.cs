using System;
using System.Collections;
using UnityEngine;

public class FadeController : MonoBehaviour
{
    public static FadeController Instance { get; private set; }

    [SerializeField] private float defaultFadeDuration = 1f;

    private Coroutine fadeCoroutine;
    private float alpha;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SetAlpha(0f);
    }

    public void FadeOut(float duration = 0f, Action onComplete = null)
    {
        StartFade(0f, 1f, duration, onComplete);
    }

    public void FadeIn(float duration = 0f, Action onComplete = null)
    {
        StartFade(1f, 0f, duration, onComplete);
    }

    private void StartFade(float startAlpha, float endAlpha, float duration, Action onComplete)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(FadeCoroutine(
            startAlpha,
            endAlpha,
            duration > 0f ? duration : defaultFadeDuration,
            onComplete));
    }

    private IEnumerator FadeCoroutine(float startAlpha, float endAlpha, float duration, Action onComplete)
    {
        float elapsedTime = 0f;
        SetAlpha(startAlpha);

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            SetAlpha(Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration));
            yield return null;
        }

        SetAlpha(endAlpha);
        fadeCoroutine = null;
        onComplete?.Invoke();
    }

    private void OnGUI()
    {
        if (alpha <= 0f)
        {
            return;
        }

        GUI.depth = -100;
        GUI.color = new Color(0f, 0f, 0f, alpha);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void SetAlpha(float alpha)
    {
        this.alpha = alpha;
    }
}
