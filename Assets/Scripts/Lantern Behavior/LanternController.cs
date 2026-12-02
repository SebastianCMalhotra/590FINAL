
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
    private bool lanternIsOn;

    [Header("Fuel")]
    [SerializeField] private LanternFuel lanternFuel;

    [Header("Flicker")]
    [SerializeField] private LanternFlicker lanternFlicker;
    [SerializeField] private float flickerCheckInterval = 1f;

    private float flickerCheckTimer;
    private int currentFlickerLevel = 1;
    void Start()
    {
        targetIntensity = lanternLight.intensity;
        lanternIsOn = targetIntensity > 0.01f;

        // Synchronize initial state, not a player input.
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

        float finalIntensity = targetIntensity * lanternFlicker.CurrentMultiplier;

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
}
