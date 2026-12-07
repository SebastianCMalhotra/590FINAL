using System.Collections.Generic;
using UnityEngine;

public class EnemyHandler : MonoBehaviour
{

    public Transform PlayerPosition; // get player rotation using PlayerHead.transform.rotation.eulerAngles to get normal (x,y,z) angles
    public LanternController PlayerLantern; // get lantern info (literally all i want is if the lantern is on or off.)
    [UnityEngine.Range(1, 4)]
    public int MaxLights = 1;
    [UnityEngine.Range(15, 30)]
    public float DistanceFromPlayer = 20;
    
    [UnityEngine.Range(5, 10)]
    public float EnemySpawnHeight = 5;

    [UnityEngine.Range(0, 5)]
    public float EnemySpawnHeightVariation = 0;


    [Header("Enemy Groups")]
    [SerializeField] private List<EnemyGroupController> enemyGroups = new List<EnemyGroupController>();

    [SerializeField] private EnemyGroupController enemyPrefab;

    private bool lanternIsOn;

    private bool isDisabled = false;
    void Start() {}

    void FixedUpdate() // hopefully it doesn't get called every frame, but like, every couple of seconds please GOD don't break something
    {
        if (isDisabled) return;
        RemoveEnemies();
    }

    public void SpawnEnemy()
    {
        if (isDisabled) return;
        if (enemyGroups.Count >= MaxLights) {return;}

        Vector3 testingPos = FindGoodLocation();
        int attempts = 0;
        while (testingPos == Vector3.zero)
        {
            testingPos = FindGoodLocation();
            attempts++;
            // if we can't find a good spot, destroy it and do whatever
            if (attempts > 30)
            {
                return;
            }
        }
        EnemyGroupController current_enemy = Instantiate(enemyPrefab);
        current_enemy.transform.position = testingPos;
        enemyGroups.Add(current_enemy);
        Debug.Log("Enemy spawned at: " + testingPos);
        current_enemy.GetComponent<LightSphereMovement>().player = PlayerPosition;
        IndividualSetLanternOn(current_enemy);
        IndividualHandleLanternInput(current_enemy);
        current_enemy.ActivateEnemy(GameMaster.Instance.AggressionLevel);
    }

    public Vector3 FindGoodLocation()
    {

        float randomHeight = EnemySpawnHeight + Random.Range(-EnemySpawnHeightVariation, EnemySpawnHeightVariation);
        float randomRadian = UnityEngine.Random.Range(0, 2 * Mathf.PI);
        Vector3 testingPosition = new Vector3(DistanceFromPlayer * Mathf.Cos(randomRadian), randomHeight, DistanceFromPlayer * Mathf.Sin(randomRadian)) + new Vector3(PlayerPosition.transform.position.x, 0, PlayerPosition.transform.position.z);

        foreach (EnemyGroupController enemy in enemyGroups)
        {

            if (enemy == null) continue;

            if (Vector3.Distance(enemy.transform.position, testingPosition) < 20)
            {
                return Vector3.zero;
            }
        }

        return testingPosition;
    }

    public void RemoveEnemies()
    {
        for (int i = enemyGroups.Count - 1; i >= 0; i--)
        {
            EnemyGroupController enemy = enemyGroups[i];
            if (enemy == null)
            {
                enemyGroups.RemoveAt(i);
            } 
            else if (enemy.MarkedForDestruction)
            {
                Destroy(enemy.gameObject);
                enemyGroups.RemoveAt(i);
            }
        }
    }


    public void SetLanternOn(bool isOn)
    {
        lanternIsOn = isOn;

        foreach (EnemyGroupController enemy in enemyGroups)
        {
            if (enemy != null)
                enemy.SetLanternOn(lanternIsOn);
        }
    }

    public void HandleLanternInput(bool isOn)
    {
        foreach (EnemyGroupController enemy in enemyGroups)
        {
            if (enemy != null)
                enemy.HandleLanternInput(isOn);
        }
    }

    private void IndividualSetLanternOn(EnemyGroupController enemy)
    {
        if (enemy != null)
        {
            enemy.SetLanternOn(PlayerLantern.lanternIsOn);
        }
    }
    private void IndividualHandleLanternInput(EnemyGroupController enemy)
    {
        if (enemy != null)
        {
            enemy.HandleLanternInput(PlayerLantern.lanternIsOn);
        }
    }

    public void DisableAll()
    {
        if (isDisabled)
            return;

        isDisabled = true;

        // Disable all existing enemies
        foreach (EnemyGroupController enemy in enemyGroups)
        {
            if (enemy != null)
                enemy.Disable();
        }

        // Stop this handler from doing anything else
        enabled = false;
    }

    public void RemoveAll()
    {
        foreach (EnemyGroupController enemy in enemyGroups)
        {
            if (enemy != null)
                Destroy(enemy.gameObject);
        }

        enemyGroups.Clear();
    }
}
