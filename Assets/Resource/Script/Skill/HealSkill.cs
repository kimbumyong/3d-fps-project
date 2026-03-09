using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealSkill : MonoBehaviour
{
    public Transform dropPoint;
    public GameObject fieldPrefab;
    public float cooldown = 12f;

    float nextReadyTime;

    public bool IsReady => Time.time >= nextReadyTime;
    public float CooldownRemain => Mathf.Max(0, nextReadyTime - Time.time);
    public float CoolDownRatio => Mathf.Clamp01(CooldownRemain / Mathf.Max(0.0001f, cooldown));

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryUse();
            Debug.Log("Èú");
        }

    }

    void TryUse()
    {
        if (Time.time < nextReadyTime) return;
        if (!fieldPrefab) return;

        var pos = dropPoint ? dropPoint.position : transform.position;
        Instantiate(fieldPrefab, pos, Quaternion.identity);

        nextReadyTime = Time.time + cooldown;
    }
}
