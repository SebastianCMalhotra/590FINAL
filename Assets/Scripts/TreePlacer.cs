using UnityEngine;

public class TreePlacer : MonoBehaviour
{
    public GameObject[] treePrefabs;
    public int count = 200;
    public float radius = 50f;
    public float maxSlope = 35f;
    public Vector2 scaleRange = new Vector2(0.8f, 1.3f);
    public LayerMask groundMask = ~0;
    public bool alignToNormal = false;
    public FuelManager fuelManager;

    [Header("Buffer Zone")]
    public Transform player;
    public float bufferRadius = 2f;
    
    [ContextMenu("Scatter")]
    void Scatter()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            if (child == GameMaster.Instance.gameObject) {continue;}
            if (Application.isPlaying) {Destroy(child);}
            else DestroyImmediate(child);
        }

        int placed = 0, attempts = 0;
        while (placed < count && attempts < count * 20)
        {
            attempts++;
            Vector2 p = Random.insideUnitCircle * radius;
            Vector3 start = transform.position + new Vector3(p.x, 500f, p.y);

            if (!Physics.Raycast(start, Vector3.down, out RaycastHit hit, 1000f, groundMask)) continue;
            if (Vector3.Angle(hit.normal, Vector3.up) > maxSlope) continue;

            if (player != null)
            {
                Vector2 a = new Vector2(hit.point.x, hit.point.z);
                Vector2 b = new Vector2(player.position.x, player.position.z);
                if (Vector2.Distance(a, b) < bufferRadius) continue;
            }

            var prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];
            Quaternion rot = alignToNormal
                ? Quaternion.FromToRotation(Vector3.up, hit.normal)
                : Quaternion.identity;
            rot *= Quaternion.Euler(0, Random.Range(0f, 360f), 0);

            var tree = Instantiate(prefab, hit.point, rot, transform);
            tree.transform.localScale *= Random.Range(scaleRange.x, scaleRange.y);
            placed++;
        }

        if (Application.isPlaying && fuelManager != null)
        {
            fuelManager.SpawnInitialFuel();
        }
    }

    void OnDrawGizmosSelected()
    {
        if (player == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player.position, bufferRadius);
    }
    
    System.Collections.IEnumerator Start()
    {
        yield return null;
        Scatter();
    }
}
