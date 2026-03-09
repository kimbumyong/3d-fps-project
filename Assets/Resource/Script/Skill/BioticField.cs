using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BioticField : MonoBehaviour
{
    public float duration = 10f;         // 유지시간
    public float radius = 4f;           // 반경
    public float healPerSecond = 10f;   // 초당 힐량
    public LayerMask targetMask;        // 대상

    float elapsed;
    float tick = 0.5f;   // 주기
    float acc;

    private void Update()
    {
        elapsed += Time.deltaTime;
        acc += Time.deltaTime;

        if (elapsed >= duration) { Destroy(gameObject); return; }

        if (acc >= tick)
        {
            float amount = healPerSecond * acc;  // 누적 시간만큼
            HealOnce(amount);
            acc = 0f;
        }
    }

    void HealOnce(float amount)
    {
        var cols = Physics.OverlapSphere(transform.position, radius, targetMask, QueryTriggerInteraction.Ignore);

        foreach (var c in cols)
        {
            // 플레이어 HP 찾기
            var ph = c.GetComponentInParent<PlayerHealth>();
            if (ph != null) { ph.Heal(amount); }
        }
    }

    // 반경 확인용
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
