using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EndingScreen : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image blackBackground;
    [SerializeField] private TMP_Text mainText;
    [SerializeField] private TMP_Text subText;

    [Header("Fade")]
    [SerializeField] private float fadeDuration = 2f;

    private bool isEnding = false;

    void Start()
    {
        SetAlpha(0f);

        mainText.gameObject.SetActive(false);
        subText.gameObject.SetActive(false);
    }

    public void ShowEnding(string mainMessage, string subMessage)
    {
        if (isEnding)
            return;

        isEnding = true;

        mainText.text = mainMessage;
        subText.text = subMessage;

        mainText.gameObject.SetActive(true);
        subText.gameObject.SetActive(true);

        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Clamp01(timer / fadeDuration);
            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(1f);
    }

    void SetAlpha(float alpha)
    {
        SetImageAlpha(blackBackground, alpha);
        SetTextAlpha(mainText, alpha);
        SetTextAlpha(subText, alpha);
    }

    void SetImageAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    void SetTextAlpha(TMP_Text text, float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }
}
