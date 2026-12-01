
using UnityEngine;

public class LanternController : MonoBehaviour
{
    [Header("Lantern")]
    public Light lanternLight;
    public float fadeSpeed = 3f;
    public float maxIntensity = 5f;

    [Header("Enemy Handler")]
    [SerializeField] private EnemyHandler enemyHandler;

    private float targetIntensity;
    private bool lanternIsOn;

    void Start()
    {
        targetIntensity = lanternLight.intensity;
        lanternIsOn = targetIntensity > 0.01f;

        // Synchronize initial state, not a player input.
        enemyHandler.SetLanternOn(lanternIsOn);
    }

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {
            lanternIsOn = !lanternIsOn;

            targetIntensity = lanternIsOn ? maxIntensity : 0f;

            // Update the actual lantern state.
            enemyHandler.SetLanternOn(lanternIsOn);

            // Report the player's actual input.
            enemyHandler.HandleLanternInput(lanternIsOn);
        }

        lanternLight.intensity = Mathf.Lerp(
            lanternLight.intensity,
            targetIntensity,
            Time.deltaTime * fadeSpeed
        );
    }
}
