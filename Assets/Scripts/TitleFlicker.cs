using UnityEngine;
using TMPro;

public class TitleFlicker : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private float minDelay = 0.08f;
    [SerializeField] private float maxDelay = 0.25f;
    [SerializeField] private float dimAlpha = 0.75f;
    [SerializeField] private float brightAlpha = 1f;

    private void Start()
    {
        if (titleText == null)
        {
            titleText = GetComponent<TextMeshProUGUI>();
        }

        StartCoroutine(FlickerRoutine());
    }

    private System.Collections.IEnumerator FlickerRoutine()
    {
        while (true)
        {
            Color c = titleText.color;
            c.a = Random.Range(dimAlpha, brightAlpha);
            titleText.color = c;

            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
        }
    }
}