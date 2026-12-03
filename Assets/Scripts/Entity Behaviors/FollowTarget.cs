
using UnityEngine;

public class LightSphereMovement : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] public Transform player;

    [Header("Movement")]
    [SerializeField] private float minimumDistance = 15f;
    [SerializeField] private float maximumDistance = 20f;
    [SerializeField] private float retreatSpeed = 50f;
    [SerializeField] private float followSpeed = 50f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 5f;

    private float randomRoll;
    void Start()
    {
        randomRoll = Random.Range(0f, 360f);
    }
    void Update()
    {
        if (player == null)
        {
            print("PLAYER NOT DETECTED");
            return;
        }

        // Face the player (ignore vertical angle)
        Vector3 lookDirection = player.position - transform.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            targetRotation *= Quaternion.Euler(0f, 0f, randomRoll);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        Vector3 offset = transform.position - player.position;
        offset.y = 0f;

        float distance = offset.magnitude;

        // Player is too close: retreat
        if (distance < minimumDistance)
        {
            Vector3 direction = offset.normalized;
            Vector3 targetPosition = player.position + direction * minimumDistance;
            targetPosition.y = transform.position.y;

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                retreatSpeed * Time.deltaTime
            );
        }
        // Player is too far: follow
        else if (distance > maximumDistance)
        {
            Debug.Log("IT'S TOO FAR");
            Vector3 direction = -offset.normalized;
            Vector3 targetPosition = player.position - direction * maximumDistance;
            targetPosition.y = transform.position.y;

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                followSpeed * Time.deltaTime
            );
        }
    }
}
