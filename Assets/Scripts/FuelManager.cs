
using UnityEngine;

public class FuelManager : MonoBehaviour
{
    [Range(0f, 1f)]
    public float SpawnFuelPercentage = 0.5f;

    public Transform treePlacer;

    [SerializeField] private FuelPickup fuelPickupPrefab;

    public LanternController lanternController;
    public LanternFuel lanternFuel;
    public Collider refuelCollider;

    private bool fuelSpawned = false;
    private int frames = 0;
    private int fuelGenerated = 0;

    //void Update()
    //{
    //    if (fuelSpawned) { return; }

    //    frames++;

    //    if (frames > 100)
    //    {
    //        fuelSpawned = true;
    //        SpawnInitialFuel();
    //    }
    //}

    public void SpawnInitialFuel()
    {
        if (fuelSpawned) return;

        fuelSpawned = true;

        if (treePlacer == null) return;

        for (int i = 0; i < treePlacer.childCount; i++)
        {
            if (Random.value > SpawnFuelPercentage)
                continue;

            Transform tree = treePlacer.GetChild(i);

            Transform sapPosition = tree.Find("TreeSapSpawnPoint");
            if (sapPosition == null) continue;

            SpawnFuel(sapPosition.position + new Vector3(0.15f, 0, 0));
        }

        print("Successfully placed " + fuelGenerated + "fuel");
    }

    private void SpawnFuel(Vector3 position)
    {
        FuelPickup currentFuel = Instantiate(fuelPickupPrefab);

        currentFuel.transform.position = position;
        currentFuel.lanternController = lanternController;
        currentFuel.lanternFuel = lanternFuel;
        currentFuel.lanternRefuelTrigger = refuelCollider;
        fuelGenerated += 1;
    }
}
