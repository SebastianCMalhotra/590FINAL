using UnityEngine;
using System.Collections;
using Oculus.Interaction.Locomotion;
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

    public int InitialTimeLeft = 315;
    [SerializeField] private int CurrentTimeLeft = 0;
    private float timerAccumulator = 0f;
    [SerializeField] private Wristwatch watch;

    [Range(0, 5)] // these are cool you can control them in the unity inspector so they can only be editted to these values.
    public int AggressionLevel = 0;
    [SerializeField] private int TimeLeftUntilEnemySpawn = 15;

    [SerializeField]  public EnemyHandler enemyHandler;

    [SerializeField] private LanternController lanternController;
    [SerializeField] private PlayerHealth playerHealth;

    [SerializeField] private EndingScreen endingScreen;
    [SerializeField] private FlashbangEffect flashBangScreen;
    [SerializeField] private FirstPersonLocomotor locomotor;
    private bool gameEnded = false;

    [Header("Snow Progression")]
    [SerializeField] private ParticleSystem snowParticleSystem;

    [Range(0.01f, 1f)]
    [SerializeField] private float snowStartRemainingPercent = 0.381f;

    [Header("Ending")]
    [SerializeField] private EntityDeathSequence entityDeathSequence;
    [SerializeField] private float endingDelay = 2f;
    [SerializeField] private EventAudio eventAudio;

    [Header("Fall Death")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float killHeight = -20;

    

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
        if (snowParticleSystem != null)
        {
            snowParticleSystem.Clear();

            var emission = snowParticleSystem.emission;
            emission.rateOverTimeMultiplier = 0f;

            snowParticleSystem.Play();
        }
        timerAccumulator = 0f;
    }

    void Update()
    {
        if (gameEnded) return;

        timerAccumulator += Time.deltaTime;

        while (timerAccumulator >= 1f)
        {
            timerAccumulator -= 1f;
            OnOneSecond();
        }

        if (playerTransform != null && playerTransform.position.y <= killHeight)
        {
            EndGame(4);
            return;
        }

        UpdateSnowIntensity();
    }

    private void UpdateSnowIntensity()
    {
        if (InitialTimeLeft <= 0)
            return;

        // Percentage of game time remaining (0 to 1)
        float remainingPercent =
            (float)CurrentTimeLeft / InitialTimeLeft;

        // Snow hasn't started yet
        if (remainingPercent > snowStartRemainingPercent)
            return;

        // Calculate intensity from 0 to 1
        float intensity =
            ((snowStartRemainingPercent - remainingPercent)
            / snowStartRemainingPercent) * 100f;

        intensity = Mathf.Clamp(intensity, 0f, 100f);

        var emission = snowParticleSystem.emission;
        emission.rateOverTime = intensity;
    }

    private void OnOneSecond()
    {
        
        CurrentTimeLeft--;
        TimeLeftUntilEnemySpawn--;
        watch.UpdateTimer(CurrentTimeLeft);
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
            EndGame(1);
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
        flashBangScreen.TriggerFlash();
        //if (PlayerCurrentHealth <= 0)
        //{
        //    EndGame();
        //    LossScenario();
        //}
    }



    public void EndGame(int scenario)
    {
        if (gameEnded)
            return;

        print("Ending Called");

        enemyHandler.RemoveAll();
        gameEnded = true;
        locomotor.DisableMovement();
        playerHealth.isDead = true;

        switch (scenario)
        {
            case 1:
                WinScenario();
                break;

            case 2:
                FrozenDeathScenario();
                break;

            case 3:
                StartCoroutine(EntityDeathScenario());
                break;

            case 4:
                FallDeathScenario();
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
        print("Frozen to death");
        endingScreen.ShowEnding(
            "FROZE TO DEATH",
            "Keep the lantern lit to stay warm."
        );
    }

    IEnumerator EntityDeathScenario()
    {
        // Play the special death sequence.
        eventAudio.PlayEntityDeathEnding();
        yield return StartCoroutine(entityDeathSequence.PlaySequence());

        // Give the scene a moment after the lights finish spawning.
        yield return new WaitForSeconds(endingDelay);

        // Show the normal ending screen.
        endingScreen.ShowEnding(
            "THEY FOUND YOU!",
            "Pretend to be one of them to stay hidden."
        );
    }

    void FallDeathScenario()
    {
        print("Fell out the world");
        endingScreen.ShowEnding(
            "FELL TO YOUR DEATH",
            "You willing jumped into the Artic waters."
        );
    }
}
