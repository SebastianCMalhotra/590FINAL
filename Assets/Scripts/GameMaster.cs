using UnityEngine;
using System.Collections;
using System.Threading;
using Unity.VisualScripting;
using System.Runtime.CompilerServices;

public class GameMaster : MonoBehaviour
{

    public static GameMaster Instance {get; private set;}
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // public int PlayerInitialHealth= 5;
    // Health is now kept track of inside PlayerHealth.cs
    [SerializeField] private int PlayerCurrentHealth = 0;
    public int InitialTimeLeft = 315;
    [SerializeField] private int CurrentTimeLeft = 0;
    public float PlayerInitialLanternFuel = 10.0f;
    private float PlayerCurrentLanternFuel = 0.0f;
    public float PlayerColdnessLevel = 0.0f; // will always start at 0 (not cold)
    
    [Range(0, 5)] // these are cool you can control them in the unity inspector so they can only be editted to these values.
    public int AggressionLevel = 0;
    [SerializeField] private int TimeLeftUntilEnemySpawn = 15;

    [SerializeField]  public EnemyHandler enemyHandler;

    [SerializeField] private LanternController lanternController;

    [SerializeField] private EndingScreen endingScreen;

    private bool GameBeaten = false;
    private Coroutine timerCoroutine; // acts as our timer that goes every second
    private IEnumerator OneSecondLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            OnOneSecond();
        }
    }

    private void OnOneSecond()
    {
        
        CurrentTimeLeft--;
        TimeLeftUntilEnemySpawn--;
        if (CurrentTimeLeft != 0 && CurrentTimeLeft % 60 == 0)
        {
            SetAggressionLevel(); // decomment this if you want to set custom aggression levels!
        }
        if (TimeLeftUntilEnemySpawn <= 0)
        {
            enemyHandler.SpawnEnemy();
            TimeLeftUntilEnemySpawn = GetEnemySpawnTime();
            Debug.Log("enemy spawned and now time left is: " + TimeLeftUntilEnemySpawn);
        }
        if (CurrentTimeLeft <= 0) 
        { 
            GameBeaten = true;
            WinScenario();
            StopTimer();
        }
    }
    private void StopTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }

    private void OnSpawnInterval()
    {
        enemyHandler.SpawnEnemy();
    }

    private void SetAggressionLevel()
    {
        switch (CurrentTimeLeft)
        {
            case 300:
                AggressionLevel = 1;
                break;
            case 240:
                AggressionLevel = 2;
                break;
            case 180:
                AggressionLevel = 3;
                break;
            case 120:
                AggressionLevel = 4;
                break;
            case 60:
                AggressionLevel = 5;
                break;
            default:
                Debug.Log("This should never be called at this point! CTL: " + CurrentTimeLeft);
                break;
        }
    }

    private int GetEnemySpawnTime()
    {
        switch (AggressionLevel)
        {
            case 1:
                return 30;
            case 2:
                return 25;
            case 3:
                return 20;
            case 4:
                return 15;
            case 5:
                return 10;
            default:
                return -1;
        }
    }

    // code that runs when the player takes damage
    public void PlayerTakeDamage()
    {
        // PlayerCurrentHealth--;
        lanternController.TriggerJumpscareFlicker();
        //if (PlayerCurrentHealth <= 0)
        //{
        //    EndGame();
        //    LossScenario();
        //}
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnGameStart();
    }

    /// <summary>
    /// This is for the game starting, aka everything here runs when we want the game to actually start
    /// </summary>
    void OnGameStart()
    {
        //PlayerCurrentHealth = PlayerInitialHealth;
        CurrentTimeLeft = InitialTimeLeft;
        PlayerCurrentLanternFuel = PlayerInitialLanternFuel;
        PlayerColdnessLevel = 0.0f;
        timerCoroutine = StartCoroutine(OneSecondLoop());
    }

    public void EndGame(int scneario)
    {
        switch (scneario)
        {
            case 1:
                WinScenario();
                break;
            case 2:
                FrozenDeathScenario();
                break;
            case 3:
                EntityDeathScenario();
                break;
        }
    }


    void WinScenario()
    {
        endingScreen.ShowEnding(
            "SURVIVED",
            "Survived to see another day."
        );
    }

    void FrozenDeathScenario()
    {
        endingScreen.ShowEnding(
            "FROZE TO DEATH",
            "Keep the lantern lit to stay warm."
        );
    }

    void EntityDeathScenario()
    {
        endingScreen.ShowEnding(
            "THEY FOUND YOU!",
            "Pretend to be one of them to stay hidden."
        );
    }
}
