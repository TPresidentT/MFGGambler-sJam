using System.Collections;
using UnityEngine;

public class TextRaiseAndFade : MonoBehaviour
{
    private float raiseSpeed = 1.25f;
    private float fadeSpeed = 6.5f;
    private float fadeDelay = 0.5f;
    private float currentAlpha = 1f;
    private bool canFade;

    private Color startColor;

    private TMPro.TextMeshProUGUI textComponent;
    private RectTransform rectTransform;

    private void Awake()
    {
        //Set variables
        textComponent = GetComponent<TMPro.TextMeshProUGUI>();
        startColor = textComponent.color;
        rectTransform = GetComponent<RectTransform>();

        //Functions and coroutines
        StartCoroutine(WaitToFade());
    }

    private void Update()
    {
        //Raise text
        rectTransform.anchoredPosition += Vector2.up * raiseSpeed * Time.deltaTime;

        //Fade text
        if (canFade)
        {
            currentAlpha -= Time.deltaTime * fadeSpeed;
            textComponent.color = new Color(startColor.r, startColor.g, startColor.b, currentAlpha);
        }
    }

    private IEnumerator WaitToFade()
    {
        yield return new WaitForSeconds(fadeDelay);
        canFade = true;
    }
}
