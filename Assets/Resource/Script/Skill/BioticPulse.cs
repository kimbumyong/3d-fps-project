using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BioticPulse : MonoBehaviour
{
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.08f; // 8% Á¤µµ
    Vector3 baseScale;

    void Awake() => baseScale = transform.localScale;

    void Update()
    {
        float s = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = new Vector3(baseScale.x * s, baseScale.y, baseScale.z * s);
    }
}
