using UnityEngine;

public class PlayButtonPulse : MonoBehaviour
{
    [SerializeField] private Vector3 baseScale = new Vector3(1f, 1f, 1f);
    [SerializeField] private float pulseAmount = 0.04f;
    [SerializeField] private float pulseSpeed = 2.2f;

    private void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = baseScale * pulse;
    }
}