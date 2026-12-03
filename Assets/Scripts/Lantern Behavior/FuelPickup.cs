
using UnityEngine;
using Oculus.Interaction;

[RequireComponent(typeof(Rigidbody))]
public class FuelPickup : MonoBehaviour
{
    [SerializeField] private LanternController lanternController;

    [Header("Fuel")]
    [SerializeField] private float refillAmount = 25f;
    [SerializeField] private LanternFuel lanternFuel;

    [Header("Lifetime")]
    [SerializeField] private float droppedLifetime = 30f;

    [Header("Interaction")]
    [SerializeField] private InteractableUnityEventWrapper grabEvents;
    [SerializeField] private Collider lanternRefuelTrigger;


    
    private bool isGrabbed;
    private bool isConsumed;
    private float lifetimeTimer;
    private bool lifetimeActive;

    private void OnEnable()
    {
        grabEvents.WhenSelect.AddListener(OnGrabbed);
        grabEvents.WhenUnselect.AddListener(OnReleased);
    }

    private void OnDisable()
    {
        grabEvents.WhenSelect.RemoveListener(OnGrabbed);
        grabEvents.WhenUnselect.RemoveListener(OnReleased);
    }

    private void Update()
    {
        if (!lifetimeActive)
            return;

        lifetimeTimer -= Time.deltaTime;

        if (lifetimeTimer <= 0f)
            Destroy(gameObject);
    }

    private void OnGrabbed()
    {
        isGrabbed = true;
        lifetimeActive = false;
    }

    private void OnReleased()
    {
        isGrabbed = false;
        lifetimeTimer = droppedLifetime;
        lifetimeActive = true;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!isGrabbed || isConsumed)
            return;

        if (other != lanternRefuelTrigger)
            return;

        TryRefuel();
    }

    private void TryRefuel()
    {
        if (lanternFuel == null)
            return;

        if (lanternFuel.CurrentFuel >= lanternFuel.MaxFuel)
            return;

        lanternFuel.RefillFuel(refillAmount);
        lanternController.TriggerRefuelEffect();

        isConsumed = true;
        Destroy(gameObject);
    }
}
