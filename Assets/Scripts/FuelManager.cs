using UnityEngine;

public class FuelManager : MonoBehaviour
{
    [Range(1, 20)]
    public int MaxAvailableFuel = 15;

    public Transform treePlacer;


    public void SpawnFuel() {}
    private void FindFuelSpawn() {}

    private GameObject GetRandomTree()
    {
        if (treePlacer == null) {return null;}

        int randomIndex = Random.Range(0, treePlacer.childCount);
        return treePlacer.GetChild(randomIndex).gameObject;

    }

}
