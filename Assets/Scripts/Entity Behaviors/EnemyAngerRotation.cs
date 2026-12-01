
using UnityEngine;

public class EnemyAngerRotation : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private float maximumRotationAngle = 120f;
    [SerializeField] private float rotationSpeed = 360f;

    [Header("Timing")]
    [SerializeField] private float minimumWait = 0.1f;
    [SerializeField] private float maximumWait = 0.4f;

    private Quaternion initialRotation;
    private Quaternion targetRotation;

    private bool isEnabled;
    private bool isWaiting;
    private float waitTimer;

    private void Start()
    {
        initialRotation = transform.localRotation;
        targetRotation = initialRotation;
    }

    private void Update()
    {
        if (!isEnabled)
            return;

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
                ChooseNewRotation();

            return;
        }

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        if (Quaternion.Angle(transform.localRotation, targetRotation) < 0.1f)
        {
            transform.localRotation = targetRotation;

            isWaiting = true;
            waitTimer = Random.Range(minimumWait, maximumWait);
        }
    }

    private void ChooseNewRotation()
    {
        float randomAngle = Random.Range(
            -maximumRotationAngle,
            maximumRotationAngle
        );

        targetRotation = initialRotation *
                         Quaternion.Euler(0f, 0f, randomAngle);

        isWaiting = false;
    }

    public void SetEnabled(bool enabled)
    {
        if (isEnabled == enabled)
            return;

        isEnabled = enabled;

        if (isEnabled)
        {
            ChooseNewRotation();
        }
        else
        {
            isWaiting = false;
            transform.localRotation = initialRotation;
        }
    }
}
