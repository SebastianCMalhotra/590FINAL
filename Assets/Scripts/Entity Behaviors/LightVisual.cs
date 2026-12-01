
using UnityEngine;
using System.Collections;

public class EnemyLightVisual : MonoBehaviour
{
    [Header("Material")]
    [SerializeField] private Renderer sphereRenderer;
    [SerializeField] private string intensityProperty = "_Intensity";

    [Header("Brightness")]
    [SerializeField] private float inactiveBrightness = 0.2f;
    [SerializeField] private float activeBrightness = 5f;
    [SerializeField] private float transitionSpeed = 20f;

    [Header("Timing")]
    [SerializeField] private float initialBlackoutDuration = 2f;
    [SerializeField] private float patternRepeatPause = 2f;

    [Header("Failed Attempt")]
    [SerializeField] private float attemptFailureBrightness = 10f;
    [SerializeField] private float attemptFailureDuration = 0.5f;
    [SerializeField] private float attemptFailureScale = 1.5f;

    private Material material;

    private float currentBrightness;
    private float targetBrightness;

    private bool isActive;
    private bool isObserved;

    private float[] flashDurations;
    private float[] pauseDurations;

    private Coroutine blinkRoutine;
    private Coroutine failureRoutine;

    private Vector3 originalScale;

    void Awake()
    {
        material = sphereRenderer.material;

        currentBrightness = inactiveBrightness;
        targetBrightness = inactiveBrightness;
        originalScale = transform.localScale;
        UpdateMaterial();
    }

    void Update()
    {
        currentBrightness = Mathf.Lerp(
            currentBrightness,
            targetBrightness,
            transitionSpeed * Time.deltaTime
        );

        UpdateMaterial();
    }

    void UpdateMaterial()
    {
        material.SetFloat(intensityProperty, currentBrightness);
    }

    public void SetPattern(float[] flashes, float[] pauses)
    {
        flashDurations = flashes;
        pauseDurations = pauses;
    }

    public void SetObserved(bool observed)
    {
        isObserved = observed;

        if (!isActive)
        {
            targetBrightness = isObserved
                ? activeBrightness
                : inactiveBrightness;
        }
    }

    public void SetActive(bool active)
    {
        isActive = active;

        StopVisualCoroutines();

        if (active)
        {
            if (flashDurations == null || pauseDurations == null)
            {
                Debug.LogError("No pattern assigned to " + gameObject.name);
                return;
            }

            blinkRoutine = StartCoroutine(BlinkPattern());
        }
        else
        {
            targetBrightness = isObserved
                ? activeBrightness
                : inactiveBrightness;
        }
    }

    IEnumerator BlinkPattern()
    {
        targetBrightness = 0f;
        yield return new WaitForSeconds(initialBlackoutDuration);

        while (isActive)
        {
            for (int i = 0; i < flashDurations.Length; i++)
            {
                targetBrightness = activeBrightness;
                yield return new WaitForSeconds(flashDurations[i]);

                targetBrightness = 0f;
                yield return new WaitForSeconds(pauseDurations[i]);
            }

            yield return new WaitForSeconds(patternRepeatPause);
        }
    }

    public void ShowAttemptFailure()
    {
        if (failureRoutine != null)
            StopCoroutine(failureRoutine);

        if (blinkRoutine != null)
            StopCoroutine(blinkRoutine);

        blinkRoutine = null;

        failureRoutine = StartCoroutine(AttemptFailureSequence());
    }

    IEnumerator AttemptFailureSequence()
    {
        targetBrightness = attemptFailureBrightness;
        transform.localScale = originalScale * attemptFailureScale;

        yield return new WaitForSeconds(attemptFailureDuration);

        transform.localScale = originalScale;
        failureRoutine = null;

        if (isActive)
            blinkRoutine = StartCoroutine(BlinkPattern());
    }

    // Used by EnemyGroupController to synchronize the failure flash.
    public void SetBrightness(float brightness)
    {
        currentBrightness = brightness;
        targetBrightness = brightness;
        UpdateMaterial();
    }

    public void TurnOff()
    {
        isActive = false;
        isObserved = false;

        StopVisualCoroutines();

        targetBrightness = 0f;
    }

    private void StopVisualCoroutines()
    {
        if (blinkRoutine != null)
            StopCoroutine(blinkRoutine);

        if (failureRoutine != null)
            StopCoroutine(failureRoutine);

        blinkRoutine = null;
        failureRoutine = null;
    }

    public void SetVisible(bool visible)
    {
        sphereRenderer.enabled = visible;
    }

    public void SetScaleMultiplier(float multiplier)
    {
        transform.localScale = originalScale * multiplier;
    }
}

//void ShowResult(Color resultColor)
//{
//    if (resultRoutine != null)
//        StopCoroutine(resultRoutine);

//    if (blinkRoutine != null)
//        StopCoroutine(blinkRoutine);

//    blinkRoutine = null;
//    resultRoutine = StartCoroutine(ResultSequence(resultColor));
//}

//IEnumerator ResultSequence(Color resultColor)
//{
//    material.SetColor(colorProperty, resultColor);
//    targetBrightness = activeBrightness;

//    yield return new WaitForSeconds(resultDuration);

//    material.SetColor(colorProperty, originalColor);
//    resultRoutine = null;

//    if (isActive)
//        blinkRoutine = StartCoroutine(BlinkPattern());
//    else
//        targetBrightness = isObserved
//            ? activeBrightness
//            : inactiveBrightness;
//}