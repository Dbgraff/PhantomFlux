using UnityEngine;
using System.Collections;
using System.Linq;

public class WindowFlicker : MonoBehaviour
{
    [SerializeField] string windowTag = "TunnelWindow";
    [SerializeField] Color flashColor = new Color(1f, 0.9f, 0.7f);
    [SerializeField] float maxIntensity = 0.15f;
    [SerializeField] float rampDuration = 0.1f;
    [SerializeField] float minGap = 0.1f;
    [SerializeField] float maxGap = 1.5f;

    [Header("Train")]
    [SerializeField] float lightSpacing = 4f;
    [SerializeField] float trainSpeed = 8f;
    [SerializeField] Vector3 trainAxis = Vector3.right;

    static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        var axis = trainAxis.normalized;
        float period = lightSpacing / trainSpeed;

        var windows = GameObject.FindGameObjectsWithTag(windowTag).OrderBy(w => Vector3.Dot(w.transform.position, axis));

        foreach(var go in windows)
        {
            var rend = go.GetComponent<Renderer>();
            if (rend == null) return;

            float posAlongAxis = Vector3.Dot(go.transform.position, axis);
            float delay = (posAlongAxis / trainSpeed) % period;

            if (delay < 0) delay += period;

            StartCoroutine(FlashLoop(rend, delay, period));
                
        }
    }

    IEnumerator FlashLoop(Renderer rend, float initialDelay, float period)
    {
        var block = new MaterialPropertyBlock();
        yield return new WaitForSeconds(initialDelay);
        while (true)
        {
            yield return Ramp(rend, block, 0f, maxIntensity, rampDuration);
            yield return Ramp(rend, block, maxIntensity, 0f, rampDuration);
            yield return new WaitForSeconds(period - rampDuration * 2f);
        }
    }

    IEnumerator Ramp(Renderer rend, MaterialPropertyBlock block, float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            rend.GetPropertyBlock(block);
            block.SetColor(EmissionColorID, flashColor * Mathf.Lerp(from, to, k));
            rend.SetPropertyBlock(block);
            yield return null;
        }
    }
}