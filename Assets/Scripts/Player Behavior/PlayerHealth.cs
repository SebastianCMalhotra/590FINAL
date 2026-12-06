
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    [Header("Freezing")]
    public float freezingRate = 5f;
    public float regenerationRate = 2f;
    public float freezeGrace = 5f;
    private float freezeGraceTimer = 0;

    [Header("References")]
    [SerializeField] private LanternController lanternController;
    void Start()
    {
        freezeGraceTimer = freezeGrace;
    }
    void Update()
    {
        if (lanternController.lanternIsOn)
        {
            // Reset grace period while lantern is on.
            freezeGraceTimer = freezeGrace;

            currentHealth += regenerationRate * Time.deltaTime;
        }
        else
        {
            // Count down the grace period.
            if (freezeGraceTimer > 0f)
            {
                freezeGraceTimer -= Time.deltaTime;
            }
            else
            {
                currentHealth -= freezingRate * Time.deltaTime;
            }
        }

        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (currentHealth <= 0) {
            GameMaster.Instance.EndGame(2);
        }
    }
}

