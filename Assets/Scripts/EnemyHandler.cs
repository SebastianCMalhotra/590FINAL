using UnityEngine;
using Unity.Collections;
using NUnit.Framework;

public class EnemyHandler : MonoBehaviour
{

    public GameObject PlayerHead; // get player rotation using PlayerHead.transform.rotation.eulerAngles to get normal (x,y,z) angles
    [UnityEngine.Range(0, 10)]
    public int MaxLights = 10;
    [UnityEngine.Range(25, 60)]
    public int TotalDegreesPerLight = 30;


    [Header("Enemy Groups")]
    [SerializeField] private EnemyGroupController[] enemyGroups;

    private bool lanternIsOn;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnLight()
    {
        Random.Range(0, 360);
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
}
