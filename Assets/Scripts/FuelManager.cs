using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer.Internal;
using UnityEngine;

public class FuelManager : MonoBehaviour
{
    [Range(50, 100)]
    public int SpawnFuelAmount = 75;

    public Transform treePlacer;

    
    [SerializeField] private FuelPickup fuelPickupPrefab;

    public LanternController lanternController;
    public LanternFuel lanternFuel;
    public Collider refuelCollider;

    private bool fuelSpawned = false;
    private int frames = 0;

    void Start() {}

    void Update()
    {
        if (fuelSpawned) {return;}
        frames++;
        if (frames > 100)
        {
            fuelSpawned = true;
            SpawnInitalFuel();
            fuelSpawned = true;
        }
    }

    private void SpawnInitalFuel()
    {
        for (int i=0; i < SpawnFuelAmount; i++)
        {
            SpawnFuel();
        }
    }

    public void SpawnFuel()
    {
        Vector3 testingPosition = FindFuelSpawn();
        int attempts = 0;
        while (testingPosition == Vector3.zero)
        {
            testingPosition = FindFuelSpawn();
            attempts++;

            if (attempts > 10) {return;}
        }

        FuelPickup current_fuel = Instantiate(fuelPickupPrefab);
        current_fuel.transform.position = testingPosition;
        current_fuel.GetComponent<FuelPickup>().lanternController = lanternController;
        current_fuel.GetComponent<FuelPickup>().lanternFuel = lanternFuel;
        current_fuel.GetComponent<FuelPickup>().lanternRefuelTrigger = refuelCollider;
    }


    private Vector3 FindFuelSpawn()
    {
        Transform tree = GetRandomTree();
        if (tree == null) {return Vector3.zero;}
        Transform sapPosition = tree.Find("TreeSapSpawnPoint");
        if (sapPosition == null) {return Vector3.zero;}
        return sapPosition.transform.position + new Vector3(0.15f, 0, 0);
    }

    private Transform GetRandomTree()
    {
        if (treePlacer == null) {return null;}

        int randomIndex = Random.Range(0, treePlacer.childCount);
        return treePlacer.GetChild(randomIndex);

    }

}
