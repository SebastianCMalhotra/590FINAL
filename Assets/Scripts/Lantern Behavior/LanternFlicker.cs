
using UnityEngine;

public class LanternFlicker : MonoBehaviour
{
    [System.Serializable]
    public class FlickerSettings
    {
        [Header("Timing")]
        public float minInterval;
        public float maxInterval;
        public float minDuration;
        public float maxDuration;

        [Header("Intensity")]
        [Range(0f, 1f)]
        public float intensityReduction;

        [Header("Frequency")]
        public float flickerSpeed;

        [Header("Ambient")]
        [Range(0f, 1f)]
        public float ambientStrength;
    }

    [Header("Flicker Level")]
    [SerializeField, Range(1, 4)]
    private int currentLevel = 1;

    [Header("Level Settings")]
    [SerializeField]
    private FlickerSettings[] levels =
    {
        // Level 1: Stable
        new FlickerSettings
        {
            minInterval = 0f,
            maxInterval = 0f,
            minDuration = 0f,
            maxDuration = 0f,
            intensityReduction = 0f,
            flickerSpeed = 0.4f,
            ambientStrength = 0.4f
        },

        // Level 2: Unstable
        new FlickerSettings
        {
            minInterval = 6f,
            maxInterval = 10f,
            minDuration = 1f,
            maxDuration = 2f,
            intensityReduction = 0.4f,
            flickerSpeed = 0.3f,
            ambientStrength = 0.5f
        },

        // Level 3: Erratic
        new FlickerSettings
        {
            minInterval = 2f,
            maxInterval = 6f,
            minDuration = 2f,
            maxDuration = 3f,
            intensityReduction = 0.6f,
            flickerSpeed = 0.2f,
            ambientStrength = 0.6f
        },

        // Level 4: Critical
        new FlickerSettings
        {
            minInterval = 0.5f,
            maxInterval = 0.8f,
            minDuration = 3f,
            maxDuration = 4f,
            intensityReduction = 0.9f,
            flickerSpeed = 0.1f,
            ambientStrength = 0.8f
        }
    };

    [Header("Response")]
    [SerializeField] private float responseSpeed = 10f;

    private float intervalTimer;
    private float flickerTimer;
    private float flickerDuration;

    private float ambientMultiplier = 1f;
    private float eventMultiplier = 1f;
    private float currentMultiplier = 1f;

    private float ambientTimer;
    private float ambientTarget = 1f;

    private bool isFlickering;

    public float CurrentMultiplier => currentMultiplier;
    public int LevelCount => levels.Length;


    [Header("Jumpscare Flicker")]
    [SerializeField] private float jumpscareDuration = 2f;
    [SerializeField] private float jumpscareFlickerSpeed = 0.05f;

    [Range(0f, 1f)]
    [SerializeField] private float jumpscareIntensityReduction = 0.95f;

    private float jumpscareTimer;
    private float jumpscareIntervalTimer;
    private float jumpscareMultiplier = 1f;
    private bool isJumpscareFlickering;
    void Start()
    {
        ScheduleNextFlicker();
    }

    void Update()
    {
        FlickerSettings settings = levels[currentLevel - 1];

        UpdateAmbient(settings);
        UpdateFlicker(settings);
        UpdateJumpscareFlicker();

        float targetMultiplier = ambientMultiplier *
            (isJumpscareFlickering ? jumpscareMultiplier : eventMultiplier);

        currentMultiplier = Mathf.Lerp(
            currentMultiplier,
            targetMultiplier,
            Time.deltaTime * responseSpeed
        );
    }

    void UpdateAmbient(FlickerSettings settings)
    {
        ambientTimer -= Time.deltaTime;

        if (ambientTimer <= 0f)
        {
            ambientTarget = Random.Range(
                1f - settings.ambientStrength,
                1f
            );

            ambientTimer = Random.Range(0.05f, 0.2f);
        }

        ambientMultiplier = Mathf.Lerp(
            ambientMultiplier,
            ambientTarget,
            Time.deltaTime * 8f
        );
    }

    void UpdateFlicker(FlickerSettings settings)
    {
        if (currentLevel <= 1)
        {
            eventMultiplier = 1f;
            isFlickering = false;
            return;
        }

        if (!isFlickering)
        {
            intervalTimer -= Time.deltaTime;

            if (intervalTimer <= 0f)
                StartFlicker(settings);
        }
        else
        {
            flickerDuration -= Time.deltaTime;
            flickerTimer -= Time.deltaTime;

            if (flickerTimer <= 0f)
            {
                eventMultiplier = Random.Range(
                    1f - settings.intensityReduction,
                    1f
                );

                flickerTimer = settings.flickerSpeed;
            }

            if (flickerDuration <= 0f)
            {
                isFlickering = false;
                eventMultiplier = 1f;

                ScheduleNextFlicker();
            }
        }
    }

    void StartFlicker(FlickerSettings settings)
    {
        isFlickering = true;

        flickerDuration = Random.Range(
            settings.minDuration,
            settings.maxDuration
        );

        flickerTimer = 0f;
    }

    void ScheduleNextFlicker()
    {
        FlickerSettings settings = levels[currentLevel - 1];

        intervalTimer = Random.Range(
            settings.minInterval,
            settings.maxInterval
        );
    }

    public void SetFlickerLevel(int level, bool triggerFlicker = true)
    {
        int previousLevel = currentLevel;

        currentLevel = Mathf.Clamp(level, 1, levels.Length);

        if (currentLevel > previousLevel && triggerFlicker && !isFlickering)
        {
            StartFlicker(levels[currentLevel - 1]);
        }
        else if (!isFlickering)
        {
            eventMultiplier = 1f;
            ScheduleNextFlicker();
        }
    }

    void UpdateJumpscareFlicker()
    {
        if (!isJumpscareFlickering)
            return;

        jumpscareTimer -= Time.deltaTime;
        jumpscareIntervalTimer -= Time.deltaTime;

        if (jumpscareIntervalTimer <= 0f)
        {
            jumpscareMultiplier = Random.Range(
                1f - jumpscareIntensityReduction,
                1f
            );

            jumpscareIntervalTimer = jumpscareFlickerSpeed;
        }

        if (jumpscareTimer <= 0f)
        {
            isJumpscareFlickering = false;
            jumpscareMultiplier = 1f;
        }
    }

    //just call lanternFlicker.TriggerJumpscareFlicker();
    public void TriggerJumpscareFlicker()
    {
        isJumpscareFlickering = true;

        jumpscareTimer = jumpscareDuration;
        jumpscareIntervalTimer = 0f;
    }
}
