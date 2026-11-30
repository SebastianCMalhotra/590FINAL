
using UnityEngine;

public class EnemyGroupController : MonoBehaviour
{
    [Header("Activation")]
    [SerializeField] private float activationDelay = 5f;
    [SerializeField] private EnemyLightVisual[] lights;

    private bool isObserved;
    private bool isActive;
    private bool lanternIsOn = true;

    private float activationTimer;
    private float inactivityTimer;

    public bool IsObserved => isObserved;
    public bool IsActive => isActive;
    public float InactivityTime => inactivityTimer;

    void Update()
    {
        if (isObserved && lanternIsOn)
        {
            activationTimer += Time.deltaTime;

            if (!isActive && activationTimer >= activationDelay)
            {
                foreach (EnemyLightVisual light in lights)
                {
                    light.SetActive(true);
                }

                isActive = true;
                Debug.Log("Enemy activated: " + gameObject.name);
            }
        }
        else
        {
            activationTimer = 0f;

            if (isActive)
            {
                foreach (EnemyLightVisual light in lights)
                {
                    light.SetActive(false);
                }

                isActive = false;
            }
        }

        if (!isObserved)
        {
            inactivityTimer += Time.deltaTime;
        }
    }

    public void SetObserved(bool observed)
    {
        if (isObserved == observed) return;

        isObserved = observed;

        if (observed)
        {
            foreach (EnemyLightVisual light in lights)
            {
                light.SetObserved(true);
            }

            inactivityTimer = 0f;
            activationTimer = 0f;

            Debug.Log("Enemy observed: " + gameObject.name);
        }
        else
        {
            foreach (EnemyLightVisual light in lights)
            {
                light.SetActive(false);
                light.SetObserved(false);
            }

            activationTimer = 0f;
            isActive = false;

            Debug.Log("Enemy no longer observed: " + gameObject.name);
        }
    }

    public void SetLanternOn(bool isOn)
    {
        lanternIsOn = isOn;

        if (!lanternIsOn)
        {
            activationTimer = 0f;

            if (isActive)
            {
                foreach (EnemyLightVisual light in lights)
                {
                    light.SetActive(false);
                }

                isActive = false;
            }
        }
    }
}
