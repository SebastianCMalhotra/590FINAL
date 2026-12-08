
using Oculus.Interaction.Samples;
using UnityEngine;
using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;

public class EnemyGroupController : MonoBehaviour
{
    private enum EnemyState
    {
        Unobserved,
        Observed,
        Active,
        Success,
        Failure,
        Disabled
    }

    [Header("Activation")]
    [SerializeField] private float activationDelay = 5f;
    [SerializeField] private EnemyLightVisual[] lights;

    private EnemyState currentState = EnemyState.Unobserved;

    private bool lanternIsOn;
    private bool isBeingLookedAt;

    private float activationTimer;
    private float inactivityTimer;

    [Header("Anger")]
    [SerializeField] private float totalInactivityDuration = 90f;
    [SerializeField] private EnemyAngerRotation angerRotation;
    private float angerInterval;
    private int anger;
    public int Anger => anger;

    public bool IsObserved =>
        currentState == EnemyState.Observed ||
        currentState == EnemyState.Active;

    public bool IsActive => currentState == EnemyState.Active;
    public bool IsSuccess => currentState == EnemyState.Success;
    public bool IsFailure => currentState == EnemyState.Failure;

    public float InactivityTime => inactivityTimer;

    [Header("Signal Pattern")]
    [SerializeField] private int minimumPulses = 3;
    [SerializeField] private int maximumPulses = 7;

    [Range(0f, 1f)]
    [SerializeField] private float longFlashChance = 0.35f;

    [SerializeField] private float shortFlashDuration = 0.2f;
    [SerializeField] private float longFlashDuration = 0.7f;

    [SerializeField] private float minimumPause = 0.2f;
    [SerializeField] private float maximumPause = 0.8f;

    [Header("Player Response")]
    [SerializeField] private float timingTolerance = 0.5f;

    private bool waitingForResponse;
    private bool isRecording;

    private float intervalStartTime;
    private int recordedIntervalIndex;

    private float[] generatedFlashes;
    private float[] generatedPauses;

    [Header("Failed Encounter")]
    [SerializeField] private Light failureSpotlight;
    [SerializeField] private float failureFlashDuration = 0.8f;
    [SerializeField] private float sphereFlashPeakBrightness = 30f;
    [SerializeField] private float spotlightPeakIntensity = 1000f;
    [SerializeField] private float failureFlashPeakScale = 3.0f;

    [Header("Success")]
    [SerializeField] private float successDisappearDelay = 1f;

    public bool MarkedForDestruction = false;
    public bool EnemyActivated = false;

    [SerializeField] private EnemyAudio enemyAudio;
    private void Start()
    {
        // took it out aren't I a stinker >:P
        // GeneratePattern();
        // UpdateLightVisibility();
        // angerInterval = totalInactivityDuration / 3f;
        // EnemyActivated = true;
    }

    // useless
    public void ActivateEnemy(int aggressionLevel)
    {
        if (currentState == EnemyState.Disabled)
            return;
        GeneratePatternWithAgression(aggressionLevel);
        UpdateLightVisibility();
        angerInterval = totalInactivityDuration / 3f;
        EnemyActivated = true;
        enemyAudio.PlaySpawnSound();
    }

    private void Update()
    {

        if (!EnemyActivated) {return;}

        switch (currentState)
        {
            case EnemyState.Unobserved:
                if (lanternIsOn)
                {
                    inactivityTimer += Time.deltaTime;
                }
                    

                if (angerInterval > 0f &&
                    inactivityTimer >= angerInterval * (anger + 1))
                {
                    IncreaseAnger();
                }
                break;

            case EnemyState.Observed:
                if (!lanternIsOn)
                {
                    ChangeState(EnemyState.Unobserved);
                    break;
                }

                activationTimer += Time.deltaTime;

                if (activationTimer >= activationDelay)
                {
                    ChangeState(EnemyState.Active);
                }
                break;

            case EnemyState.Active:
                // Active-state behavior is handled by lantern input.
                break;

            case EnemyState.Disabled:

                activationTimer = 0f;
                inactivityTimer = 0f;

                ResetRecording();

                // Turn off all enemy lights.
                foreach (EnemyLightVisual light in lights)
                {
                    if (light != null)
                    {
                        light.SetActive(false);
                        light.SetObserved(false);
                        light.SetBrightness(0f);
                        light.SetVisible(false);
                    }
                }

                // Disable anger rotation.
                if (angerRotation != null)
                    angerRotation.SetEnabled(false);

                // Disable failure spotlight.
                if (failureSpotlight != null)
                {
                    failureSpotlight.intensity = 0f;
                    failureSpotlight.enabled = false;
                }

                // Stop enemy movement.
                LightSphereMovement movement = GetComponent<LightSphereMovement>();

                if (movement != null)
                    movement.enabled = false;

                Debug.Log("ENEMY DISABLED: " + gameObject.name);

                break;
        }
    }

    public void SetObserved(bool observed)
    {
        isBeingLookedAt = observed;

        if (currentState == EnemyState.Success ||
            currentState == EnemyState.Failure)
            return;

        if (observed && lanternIsOn)
        {
            if (currentState == EnemyState.Unobserved)
                ChangeState(EnemyState.Observed);
        }
        else if (!observed && currentState == EnemyState.Observed)
        {
            ChangeState(EnemyState.Unobserved);
        }
    }

    public void SetLanternOn(bool isOn)
    {
        lanternIsOn = isOn;

        if (currentState == EnemyState.Success ||
            currentState == EnemyState.Failure)
            return;

        if (!lanternIsOn && currentState == EnemyState.Observed)
        {
            ChangeState(EnemyState.Unobserved);
        }
        else if (lanternIsOn &&
                 isBeingLookedAt &&
                 currentState == EnemyState.Unobserved)
        {
            ChangeState(EnemyState.Observed);
        }
    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState == EnemyState.Disabled &&
    newState != EnemyState.Disabled)
            return;

        if (currentState == newState)
            return;

        currentState = newState;

        switch (currentState)
        {
            case EnemyState.Unobserved:
                activationTimer = 0f;

                foreach (EnemyLightVisual light in lights)
                {
                    light.SetActive(false);
                    light.SetObserved(false);
                }

                Debug.Log("Enemy unobserved: " + gameObject.name);
                break;

            case EnemyState.Observed:
                activationTimer = 0f;

                // Inactivity timer is intentionally NOT reset.
                // It pauses while the enemy is observed.

                foreach (EnemyLightVisual light in lights)
                {
                    light.SetObserved(true);
                }

                Debug.Log("Enemy observed: " + gameObject.name);
                break;

            case EnemyState.Active:
                ResetRecording();

                foreach (EnemyLightVisual light in lights)
                {
                    light.SetActive(true);
                }

                Debug.Log("Enemy activated: " + gameObject.name);
                break;

            case EnemyState.Success:
                ResetRecording();

                foreach (EnemyLightVisual light in lights)
                {
                    light.TurnOff();
                }

                StartCoroutine(DestroyAfterSuccess());
                //foreach (EnemyLightVisual light in lights)
                //{
                //    light.SetActive(false);
                //    light.ShowSuccess();
                //}

                Debug.Log("ENEMY SUCCESS: " + gameObject.name);
                break;

            case EnemyState.Failure:
                ResetRecording();
                enemyAudio.PlayJumpscareSound();
                StartCoroutine(CompleteFailureSequence());
                //foreach (EnemyLightVisual light in lights)
                //{
                //    light.SetActive(false);
                //    light.ShowFailure();
                //}
                Debug.Log("ENCOUNTER FAILED: " + gameObject.name);
                break;
                
        }
    }

    private void IncreaseAnger()
    {
        if (anger >= 2)
        {
            ChangeState(EnemyState.Failure);
            return;
        }

        anger++;

        UpdateLightVisibility();

        Debug.Log(
            "ENEMY ANGER INCREASED: " + gameObject.name +
            " | Anger: " + anger
        );
    }

    private void UpdateLightVisibility()
    {
        for (int i = 0; i < lights.Length; i++)
        {
            // First light is always visible.
            // Second appears at anger 1.
            // Third appears at anger 2.
            lights[i].SetVisible(i <= anger);
        }
        angerRotation.SetEnabled(anger >= 2);
    }

    public void TriggerSuccess()
    {
        if (currentState == EnemyState.Active)
            ChangeState(EnemyState.Success);
    }

    private void GeneratePattern()
    {
        int pulseCount = Random.Range(
            minimumPulses,
            maximumPulses + 1
        );

        generatedFlashes = new float[pulseCount];
        generatedPauses = new float[pulseCount];

        for (int i = 0; i < pulseCount; i++)
        {
            bool isLong = Random.value < longFlashChance;

            generatedFlashes[i] = isLong
                ? longFlashDuration
                : shortFlashDuration;

            generatedPauses[i] = Random.Range(
                minimumPause,
                maximumPause
            );
        }

        foreach (EnemyLightVisual light in lights)
        {
            light.SetPattern(generatedFlashes, generatedPauses);
        }

        Debug.Log(
            gameObject.name + " generated " + pulseCount + " pulses."
        );
    }

    public void GeneratePatternWithAgression(int aggressionLevel)
    {
        int pulseCount = Random.Range(minimumPulses, minimumPulses + aggressionLevel + 1);

        generatedFlashes = new float[pulseCount];
        generatedPauses = new float[pulseCount];

        for (int i = 0; i < pulseCount; i++)
        {
            bool isLong = Random.value < longFlashChance;

            generatedFlashes[i] = isLong
                ? longFlashDuration
                : shortFlashDuration;

            generatedPauses[i] = Random.Range(
                minimumPause,
                maximumPause
            );
        }

        foreach (EnemyLightVisual light in lights)
        {
            light.SetPattern(generatedFlashes, generatedPauses);
        }

        Debug.Log(
            gameObject.name + " generated " + pulseCount + " pulses."
        );
    }

    public void HandleLanternInput(bool isOn)
    {
        if (currentState != EnemyState.Active)
            return;

        if (!isRecording)
        {
            if (!isOn)
            {
                waitingForResponse = true;
                Debug.Log("Enemy response armed: " + gameObject.name);
            }
            else if (waitingForResponse)
            {
                StartRecording();
            }

            return;
        }

        float duration = Time.time - intervalStartTime;

        if (!CheckInterval(duration))
        {
            HandleAttemptFailure();
            return;
        }

        if (recordedIntervalIndex == generatedFlashes.Length * 2 - 2)
        {
            TriggerSuccess();
            return;
        }

        recordedIntervalIndex++;
        intervalStartTime = Time.time;
    }

    private void StartRecording()
    {
        isRecording = true;
        recordedIntervalIndex = 0;
        intervalStartTime = Time.time;

        Debug.Log("Player started mimicking: " + gameObject.name);
    }

    private bool CheckInterval(float actualDuration)
    {
        int pulseIndex = recordedIntervalIndex / 2;

        float expectedDuration;

        if (recordedIntervalIndex % 2 == 0)
        {
            expectedDuration = generatedFlashes[pulseIndex];
        }
        else
        {
            expectedDuration = generatedPauses[pulseIndex];
        }

        float difference = Mathf.Abs(actualDuration - expectedDuration);

        Debug.Log(
            "Expected: " + expectedDuration.ToString("F2") +
            " | Actual: " + actualDuration.ToString("F2") +
            " | Difference: " + difference.ToString("F2")
        );

        return difference <= timingTolerance;
    }

    private void ResetRecording()
    {
        waitingForResponse = false;
        isRecording = false;
        recordedIntervalIndex = 0;
        intervalStartTime = 0f;
    }

    private void HandleAttemptFailure()
    {
        Debug.Log("ENEMY ATTEMPT FAILED: " + gameObject.name);

        ResetRecording();

        IncreaseAnger();

        if (currentState == EnemyState.Failure)
            return;

        foreach (EnemyLightVisual light in lights)
        {
            light.ShowAttemptFailure();
        }
    }

    private IEnumerator DestroyAfterSuccess()
    {
        yield return new WaitForSeconds(successDisappearDelay);

        Destroy(gameObject);
    }

    private IEnumerator CompleteFailureSequence()
    {
        // Stop all normal blinking.
        foreach (EnemyLightVisual light in lights)
        {
            light.SetActive(false);
            light.SetBrightness(0f);
        }

        if (failureSpotlight != null)
        {
            failureSpotlight.enabled = true;
            failureSpotlight.intensity = 0f;
        }

        float elapsed = 0f;
        bool damageApplied = false;

        
        GameMaster.Instance.PlayerTakeDamage();

        while (elapsed < failureFlashDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / failureFlashDuration);

            // Shared flash curve: rises to maximum, then falls to zero.
            float flashAmount = Mathf.Sin(progress * Mathf.PI);
            //if (!damageApplied && progress >= 0.4f)
            //{
            //    damageApplied = true;
            //    GameMaster.Instance.PlayerTakeDamage();
            //}
            float sphereBrightness =
                sphereFlashPeakBrightness * flashAmount;

            float spotlightIntensity =
                spotlightPeakIntensity * flashAmount;

            foreach (EnemyLightVisual light in lights)
            {
                light.SetBrightness(sphereBrightness);
                light.SetScaleMultiplier(
                Mathf.Lerp(1f, failureFlashPeakScale, flashAmount)
            );
            }

            if (failureSpotlight != null)
            {
                failureSpotlight.intensity = spotlightIntensity;
            }

            yield return null;
        }

        // Ensure everything is completely dark before disappearing.
        foreach (EnemyLightVisual light in lights)
        {
            light.SetBrightness(0f);
            light.SetVisible(false);
        }

        if (failureSpotlight != null)
        {
            failureSpotlight.intensity = 0f;
            failureSpotlight.enabled = false;
        }

        //GameMaster.Instance.PlayerTakeDamage();

        Destroy(gameObject);
    }

    public void Disable()
    {
        if (currentState == EnemyState.Disabled)
            return;

        // Stop all ongoing coroutines (success/failure sequences).
        StopAllCoroutines();

        // Stop all enemy logic.
        EnemyActivated = false;
        ResetRecording();

        // Transition to disabled state.
        ChangeState(EnemyState.Disabled);
    }
}
