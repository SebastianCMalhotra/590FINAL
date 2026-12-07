
using UnityEngine;

public class LanternFuel : MonoBehaviour
{
    [Header("Fuel")]
    [SerializeField] private float maxFuel = 180f;
    [SerializeField] private float currentFuel = 180f;
    [SerializeField] private float consumptionRate = 1f;

    public float CurrentFuel => currentFuel;
    public float MaxFuel => maxFuel;
    public float FuelPercentage => currentFuel / maxFuel;

    public bool HasFuel()
    {
        return currentFuel > 0f;
    }

    public void ConsumeFuel(float amount)
    {
        currentFuel = Mathf.Max(0f, currentFuel - amount);
    }

    public void RefillFuel(float amount)
    {
        currentFuel = Mathf.Min(maxFuel, currentFuel + amount);
    }

    public void ConsumeOverTime(float deltaTime)
    {
        ConsumeFuel(consumptionRate * deltaTime);
    }

    public float GetFuel()
    {
        return currentFuel;
    }
}
