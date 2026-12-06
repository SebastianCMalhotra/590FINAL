
using UnityEngine;

public class FreezingEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Material frostMaterial;

    [Header("Effect")]
    [SerializeField] private float maxOpacity = 0.8f;
    [SerializeField] private float fadeSpeed = 2f;

    private float currentOpacity;

    void Update()
    {
        // Convert health into an opacity value.
        float healthPercent =
            playerHealth.currentHealth / playerHealth.maxHealth;

        float targetOpacity =
            (1f - healthPercent) * maxOpacity;

        // Smoothly transition toward the target opacity.
        currentOpacity = Mathf.Lerp(
            currentOpacity,
            targetOpacity,
            Time.deltaTime * fadeSpeed
        );

        frostMaterial.SetFloat("_Opacity", currentOpacity);
    }
}
