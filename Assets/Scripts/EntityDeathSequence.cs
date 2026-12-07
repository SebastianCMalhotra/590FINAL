
using UnityEngine;
using System.Collections;

public class EntityDeathSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject lightPrefab;

    [Header("Spawning")]
    [SerializeField] private float spawnDistance = 12f;
    [SerializeField] private float minHeight = 2f;
    [SerializeField] private float maxHeight = 5f;
    [SerializeField] private int lightCount = 80;

    [Header("Timing")]
    [SerializeField] private float sequenceDuration = 25f;
    [SerializeField] private float initialSpawnDelay = 1.5f;
    [SerializeField] private float finalSpawnDelay = 0.05f;

    [Header("Brightness")]
    [SerializeField] private string intensityProperty = "_Intensity";
    [SerializeField] private float maxBrightness = 5f;
    [SerializeField] private float fadeDuration = 0.5f;

    public IEnumerator PlaySequence()
    {
        yield return StartCoroutine(SpawnLights());
    }

    private IEnumerator SpawnLights()
    {
        float elapsed = 0f;
        int spawned = 0;

        while (elapsed < sequenceDuration && spawned < lightCount)
        {
            SpawnOneLight();
            spawned++;

            float progress = elapsed / sequenceDuration;

            // Exponential acceleration.
            float delay = Mathf.Lerp(
                initialSpawnDelay,
                finalSpawnDelay,
                progress * progress
            );

            yield return new WaitForSeconds(delay);
            elapsed += delay;
        }
    }

    private void SpawnOneLight()
    {
        float angle = Random.Range(0f, 360f);

        Vector3 direction = new Vector3(
            Mathf.Sin(angle * Mathf.Deg2Rad),
            0f,
            Mathf.Cos(angle * Mathf.Deg2Rad)
        );

        Vector3 position = player.position + direction * spawnDistance;

        position.y += Random.Range(minHeight, maxHeight);

        GameObject spawnedLight = Instantiate(
            lightPrefab,
            position,
            Quaternion.identity
        );

        Renderer rend = spawnedLight.GetComponentInChildren<Renderer>();

        if (rend == null)
            return;

        Material mat = rend.material;

        mat.SetFloat(intensityProperty, 0f);

        StartCoroutine(FadeLight(mat));
    }

    private IEnumerator FadeLight(Material mat)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            mat.SetFloat(
                intensityProperty,
                Mathf.Lerp(0f, maxBrightness, progress)
            );

            yield return null;
        }

        mat.SetFloat(intensityProperty, maxBrightness);
    }
}
