
using UnityEngine;

public class LookDetector : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionDistance = 40f;
    [SerializeField] private float detectionRadius = 0.15f;
    [SerializeField] private LayerMask enemyLayers;

    private EnemyGroupController currentEnemy;

    void Update()
    {
        EnemyGroupController detectedEnemy = null;

        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.SphereCast(
            ray,
            detectionRadius,
            out RaycastHit hit,
            detectionDistance,
            enemyLayers,
            QueryTriggerInteraction.Collide))
        {
            detectedEnemy =
                hit.collider.GetComponentInParent<EnemyGroupController>();
        }

        if (detectedEnemy != currentEnemy)
        {
            if (currentEnemy != null)
                currentEnemy.SetObserved(false);

            currentEnemy = detectedEnemy;

            if (currentEnemy != null)
                currentEnemy.SetObserved(true);
        }
    }

    void OnDisable()
    {
        if (currentEnemy != null)
        {
            currentEnemy.SetObserved(false);
            currentEnemy = null;
        }
    }
}
