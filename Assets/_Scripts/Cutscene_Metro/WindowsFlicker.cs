using UnityEngine;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

public class WindowFlicker : MonoBehaviour
{

    [Header("Settings")]
    [SerializeField] string windowTag = "TunnelWindow";
    [SerializeField] Color flashColor = new Color(1f, 0.9f, 0.7f);
    [SerializeField] float maxIntensity = 0.15f;
    [SerializeField] float rampDuration = 0.1f;
    [SerializeField] float stationIntensivity = 0.5f;


    [Header("Train")]
    [SerializeField] float lightSpacing = 4f;
    [SerializeField] float trainSpeed = 8f;
    [SerializeField] Vector3 trainAxis = Vector3.right;

    static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    List<Renderer> windowRenderers = new List<Renderer>();
    List<Coroutine> activeCoroutines = new List<Coroutine>(); 

    void Start()
    {
        var axis = trainAxis.normalized;
        float period = lightSpacing / trainSpeed;

        var windows = GameObject.FindGameObjectsWithTag(windowTag).OrderBy(w => Vector3.Dot(w.transform.position, axis));

        foreach(var go in windows)
        {
            var rend = go.GetComponent<Renderer>();
            if (rend == null) continue;
            windowRenderers.Add(rend);

            float posAlongAxis = Vector3.Dot(go.transform.position, axis);
            float delay = (posAlongAxis / trainSpeed) % period;

            if (delay < 0) delay += period;

            activeCoroutines.Add(StartCoroutine(FlashLoop(rend, delay, period)));
                
        }
    }

    public void TriggerTunnelExit()
    {
        var axis = trainAxis.normalized;
        float frontPos = windowRenderers.Max(r => Vector3.Dot(r.transform.position, axis));

        for (int i = 0; i < windowRenderers.Count; i++)
        {
            float pos = Vector3.Dot(windowRenderers[i].transform.position, axis);
            float delay = (frontPos - pos) / trainSpeed;

            StopCoroutine(SwitchToSteady(windowRenderers[i], delay));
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

    IEnumerator SwitchToSteady(Renderer rend, float delay)
    {
        var block = new MaterialPropertyBlock();
        yield return new WaitForSeconds(delay);

        rend.GetPropertyBlock(block);
        Vector4 start = block.GetVector(EmissionColorID);

        float t = 0f;
        while(t < rampDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / rampDuration);
            rend.GetPropertyBlock(block);
            block.SetColor(EmissionColorID, Vector4.Lerp(start, flashColor * stationIntensivity, k));
            rend.SetPropertyBlock(block);
            yield return null;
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