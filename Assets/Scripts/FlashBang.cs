
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FlashbangEffect : MonoBehaviour
{
    [SerializeField] private Image flashOverlay;
    [SerializeField] private float fadeInDuration = 0.1f;
    [SerializeField] private float holdDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 2f;

    private Coroutine flashCoroutine;

    public void TriggerFlash()
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        flashOverlay.enabled = true;

        // Fade in
        yield return Fade(0f, 1f, fadeInDuration);

        // Hold white
        yield return new WaitForSeconds(holdDuration);

        // Fade out
        yield return Fade(1f, 0f, fadeOutDuration);

        flashOverlay.enabled = false;
        flashCoroutine = null;
    }

    private IEnumerator Fade(float start, float end, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            Color color = flashOverlay.color;
            color.a = Mathf.Lerp(start, end, elapsed / duration);
            flashOverlay.color = color;

            yield return null;
        }

        Color finalColor = flashOverlay.color;
        finalColor.a = end;
        flashOverlay.color = finalColor;
    }
}
