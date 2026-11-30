


using UnityEngine;

public class LightSphereMovement : MonoBehaviour
{

    //    [SerializeField] private Transform target;
    //    [SerializeField] private Vector3 offset;

    //    void LateUpdate()
    //    {
    //        if (target == null) return;

    //        transform.position = target.position + offset;
    //    }
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Movement")]
    [SerializeField] private float minimumDistance = 15f;
    [SerializeField] private float maximumDistance = 20f;
    [SerializeField] private float retreatSpeed = 50f;
    [SerializeField] private float followSpeed = 50f;

    void Update()
    {
        if (player == null)
        {
            print("PLAYER NOT DETECTED");
            return;
        }

        Vector3 offset = transform.position - player.position;
        offset.y = 0f;

        float distance = offset.magnitude;

        // Player is too close: retreat
        if (distance < minimumDistance)
        {
            Vector3 direction = offset.normalized;
            Vector3 targetPosition = player.position + direction * minimumDistance;

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                retreatSpeed * Time.deltaTime
            );
        }
        // Player is too far: follow
        else if (distance > maximumDistance)
        {
            Vector3 direction = -offset.normalized;
            Vector3 targetPosition = player.position - direction * maximumDistance;

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                followSpeed * Time.deltaTime
            );
        }
    }
}