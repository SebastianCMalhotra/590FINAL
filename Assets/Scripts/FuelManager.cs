using Unity.VisualScripting;
using UnityEngine;

public class FuelManager : MonoBehaviour
{
    [Range(1, 20)]
    public int SpawnFuelAmount = 15;

    public Transform treePlacer;

    
    [SerializeField] private FuelPickup fuelPickupPrefab;

    public LanternController lanternController;
    public LanternFuel lanternFuel;
    public Collider refuelCollider;

    private bool canStart = false;
    private bool hasRunAtStart = false;

    void Start() {}

    void Update()
    {
        if (hasRunAtStart) {return;}

        if (treePlacer.childCount >= treePlacer.GetComponent<TreePlacer>().count) {canStart=true;}

        if (!canStart) {return;}

        for (int i=0; i<SpawnFuelAmount; i++) {SpawnFuel();}
        hasRunAtStart = true;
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
        return sapPosition.transform.position;
    }

    private Transform GetRandomTree()
    {
        if (treePlacer == null) {return null;}

        int randomIndex = Random.Range(0, treePlacer.childCount);
        return treePlacer.GetChild(randomIndex);

    }

}
