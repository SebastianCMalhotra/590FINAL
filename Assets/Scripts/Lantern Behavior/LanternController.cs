
using UnityEngine;

public class LanternController : MonoBehaviour
{
    [Header("Lantern")]
    public Light lanternLight;
    public float fadeSpeed = 3f;
    public float minIntensity = 0.5f;
    public float maxIntensity = 5f;

    [Header("Enemy Handler")]
    [SerializeField] private EnemyHandler enemyHandler;

    private float targetIntensity;
    public bool lanternIsOn;

    [Header("Fuel")]
    [SerializeField] private LanternFuel lanternFuel;

    [Header("Flicker")]
    [SerializeField] private LanternFlicker lanternFlicker;
    [SerializeField] private float flickerCheckInterval = 1f;

    private float flickerCheckTimer;
    private int currentFlickerLevel = 1;

    [Header("Refuel Effect")]
    [SerializeField] private float refuelBoostMultiplier = 2f;
    [SerializeField] private float refuelDuration = 1.5f;

    [Header("Jumpscare Penalty")]
    [SerializeField] private float jumpscareFuelPenalty = 20f;
    private float refuelTimer;
    private float refuelMultiplier = 1f;

    void Start()
    {
        targetIntensity = lanternLight.intensity;
        lanternIsOn = targetIntensity > 0.01f;

        enemyHandler.SetLanternOn(lanternIsOn);
        UpdateFlickerLevel();
    }

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {
            if (!lanternIsOn && !lanternFuel.HasFuel())
                return;

            lanternIsOn = !lanternIsOn;

            targetIntensity = lanternIsOn
                ? Mathf.Lerp(minIntensity, maxIntensity, lanternFuel.FuelPercentage)
                : 0f;

            enemyHandler.SetLanternOn(lanternIsOn);
            enemyHandler.HandleLanternInput(lanternIsOn);
        }

        if (lanternIsOn)
        {
            targetIntensity = Mathf.Lerp(
                minIntensity,
                maxIntensity,
                lanternFuel.FuelPercentage
            );
        }

        // Update refuel multiplier.
        if (refuelTimer > 0f)
        {
            refuelTimer -= Time.deltaTime;

            float progress = Mathf.Clamp01(refuelTimer / refuelDuration);

            refuelMultiplier = Mathf.Lerp(
                1f,
                refuelBoostMultiplier,
                progress
            );
        }
        else
        {
            refuelMultiplier = 1f;
        }

        // Combine all brightness multipliers.
        float finalIntensity =
            targetIntensity *
            lanternFlicker.CurrentMultiplier *
            refuelMultiplier;

        lanternLight.intensity = Mathf.Lerp(
            lanternLight.intensity,
            finalIntensity,
            Time.deltaTime * fadeSpeed
        );

        if (lanternIsOn)
        {
            lanternFuel.ConsumeOverTime(Time.deltaTime);

            if (!lanternFuel.HasFuel())
            {
                lanternIsOn = false;
                targetIntensity = 0f;

                enemyHandler.SetLanternOn(false);
            }
        }

        flickerCheckTimer += Time.deltaTime;

        if (flickerCheckTimer >= flickerCheckInterval)
        {
            flickerCheckTimer = 0f;
            UpdateFlickerLevel();
        }
    }

    public void TriggerRefuelEffect()
    {
        if (!lanternIsOn || refuelDuration <= 0f)
            return;

        refuelTimer = refuelDuration;
        refuelMultiplier = refuelBoostMultiplier;
    }

    void UpdateFlickerLevel()
    {
        float fuelPercentage = lanternFuel.FuelPercentage;

        int levelCount = lanternFlicker.LevelCount;

        int newLevel = Mathf.Clamp(
            levelCount - Mathf.FloorToInt(fuelPercentage * levelCount),
            1,
            levelCount
        );

        if (newLevel != currentFlickerLevel)
        {
            currentFlickerLevel = newLevel;
            lanternFlicker.SetFlickerLevel(newLevel);
        }
    }

    public void TriggerJumpscareFlicker()
    {
        lanternFlicker.TriggerJumpscareFlicker();
        lanternFuel.ConsumeFuel(jumpscareFuelPenalty);
        if (lanternFuel.GetFuel() <= 0)
        {
            GameMaster.Instance.EndGame(3);
        }
    }
}
