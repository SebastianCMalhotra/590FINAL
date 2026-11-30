
using UnityEngine;
using System.Collections;

public class EnemyLightVisual : MonoBehaviour
{
    [Header("Material")]
    [SerializeField] private Renderer sphereRenderer;
    [SerializeField] private string intensityProperty = "_Intensity";
    [SerializeField] private string colorProperty = "_Color";

    [Header("Brightness")]
    [SerializeField] private float inactiveBrightness = 0.2f;
    [SerializeField] private float activeBrightness = 5f;
    [SerializeField] private float transitionSpeed = 20f;

    [Header("Random Blink Pattern")]
    [SerializeField] private int minimumPulses = 3;
    [SerializeField] private int maximumPulses = 7;

    [Range(0f, 1f)]
    [SerializeField] private float longFlashChance = 0.35f;

    [SerializeField] private float shortFlashDuration = 0.2f;
    [SerializeField] private float longFlashDuration = 0.7f;

    [SerializeField] private float minimumPause = 0.2f;
    [SerializeField] private float maximumPause = 0.8f;
    [SerializeField] private float patternRepeatPause = 2f;
    [SerializeField] private float initialBlackoutDuration = 2f;

    [Header("Test Results")]
    [SerializeField] private Color successColor = Color.green;
    [SerializeField] private Color failureColor = Color.red;
    [SerializeField] private float resultDuration = 3f;

    private Material material;
    private Color originalColor;

    private float currentBrightness;
    private float targetBrightness;

    private bool isActive;
    private bool isObserved;

    private Coroutine blinkRoutine;
    private Coroutine resultRoutine;

    private BlinkPulse[] generatedPattern;

    private struct BlinkPulse
    {
        public float duration;
        public float pauseAfter;
    }

    void Awake()
    {
        material = sphereRenderer.material;

        originalColor = material.GetColor(colorProperty);

        currentBrightness = inactiveBrightness;
        targetBrightness = inactiveBrightness;

        UpdateMaterial();

        GeneratePattern();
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

    void GeneratePattern()
    {
        int pulseCount = Random.Range(
            minimumPulses,
            maximumPulses + 1
        );

        generatedPattern = new BlinkPulse[pulseCount];

        for (int i = 0; i < pulseCount; i++)
        {
            bool isLong = Random.value < longFlashChance;

            generatedPattern[i] = new BlinkPulse
            {
                duration = isLong
                    ? longFlashDuration
                    : shortFlashDuration,

                pauseAfter = Random.Range(
                    minimumPause,
                    maximumPause
                )
            };
        }

        Debug.Log(
            gameObject.name + " generated a pattern with "
            + pulseCount + " flashes."
        );
    }

    public void SetActive(bool active)
    {
        isActive = active;

        if (blinkRoutine != null)
            StopCoroutine(blinkRoutine);

        if (resultRoutine != null)
            StopCoroutine(resultRoutine);

        blinkRoutine = null;
        resultRoutine = null;

        material.SetColor(colorProperty, originalColor);

        if (active)
        {
            blinkRoutine = StartCoroutine(BlinkPattern());
        }
        else
        {
            targetBrightness = isObserved
                ? activeBrightness
                : inactiveBrightness;
        }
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

    IEnumerator BlinkPattern()
    {
        // Initial blackout before the first sequence
        targetBrightness = 0f;
        yield return new WaitForSeconds(initialBlackoutDuration);

        while (isActive)
        {
            foreach (BlinkPulse pulse in generatedPattern)
            {
                // Flash ON
                targetBrightness = activeBrightness;
                yield return new WaitForSeconds(pulse.duration);

                // Flash OFF
                targetBrightness = 0f;
                yield return new WaitForSeconds(pulse.pauseAfter);
            }

            // Pause before repeating the entire pattern
            yield return new WaitForSeconds(patternRepeatPause);
        }
    }

    public void ShowSuccess()
    {
        ShowResult(successColor);
    }

    public void ShowFailure()
    {
        ShowResult(failureColor);
    }

    void ShowResult(Color resultColor)
    {
        if (resultRoutine != null)
            StopCoroutine(resultRoutine);

        if (blinkRoutine != null)
            StopCoroutine(blinkRoutine);

        blinkRoutine = null;

        resultRoutine = StartCoroutine(ResultSequence(resultColor));
    }

    IEnumerator ResultSequence(Color resultColor)
    {
        material.SetColor(colorProperty, resultColor);
        targetBrightness = activeBrightness;

        yield return new WaitForSeconds(resultDuration);

        material.SetColor(colorProperty, originalColor);

        resultRoutine = null;

        if (isActive)
        {
            blinkRoutine = StartCoroutine(BlinkPattern());
        }
        else
        {
            targetBrightness = inactiveBrightness;
        }
    }
}
