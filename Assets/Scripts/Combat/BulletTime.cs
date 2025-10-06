using UnityEngine;
using System.Collections;

/// <summary>
/// Smooth bullet-time manager. Use BulletTime.Instance.StartSlowMotion(duration, scale);
/// Handles Time.timeScale and Time.fixedDeltaTime safely.
/// </summary>
public class BulletTime : MonoBehaviour
{
    public static BulletTime Instance { get; private set; }
    [Range(0.01f,1f)] public float defaultScale = 1f;
    [Range(0.01f,1f)] public float minScale = 0.2f;
    public float transitionSpeed = 8f;

    float targetScale = 1f;
    Coroutine current;

    void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void OnDestroy() {
        if (Instance == this) Instance = null;
    }

    void Update() {
        // smooth lerp of Time.timeScale
        if (Mathf.Approximately(Time.timeScale, targetScale)) return;
        Time.timeScale = Mathf.Lerp(Time.timeScale, targetScale, Mathf.Clamp01(Time.unscaledDeltaTime * transitionSpeed));
        // keep fixedDeltaTime proportional to timeScale to maintain physics stability
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
        // optional clamp
        if (Mathf.Abs(Time.timeScale - targetScale) < 0.001f) Time.timeScale = targetScale;
    }

    /// <summary>
    /// Start bullet time for duration seconds (unscaled). If scale omitted, uses minScale.
    /// </summary>
    public void StartSlowMotion(float duration, float scale = -1f) {
        if (scale <= 0) scale = minScale;
        if (current != null) StopCoroutine(current);
        current = StartCoroutine(SlowMotionRoutine(duration, scale));
    }

    IEnumerator SlowMotionRoutine(float duration, float scale) {
        // set target
        targetScale = scale;
        // wait for duration in unscaled time
        float timer = 0f;
        while (timer < duration) {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        // restore
        targetScale = defaultScale;
        current = null;
    }

    /// <summary>
    /// Immediately cancel and reset time scale to default.
    /// </summary>
    public void Reset() {
        if (current != null) { StopCoroutine(current); current = null; }
        targetScale = defaultScale;
        Time.timeScale = defaultScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }
}
