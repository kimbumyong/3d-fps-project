using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    public float maxHp = 200f;
    private float hp;

    [Header("UI")]
    public Canvas hpCanvas;               // Hp바 캔버스
    public Image hpFill;                  // Hp바

    [Header("Visibility")]
    public float visibleDistance = 0.2f;
    private Camera mainCam;

    [Header("Respawn Settings")]
    public float respawnDelay = 1.5f;     // 리스폰까지 대기 시간

    Vector3 spawnPos;
    Quaternion spawnRot;
    bool isDead;
    Collider[] cols;
    Renderer[] rends;
    Behaviour[] toDisableOnDeath;

    void Awake()
    {
        hp = maxHp;
        mainCam = Camera.main;
        spawnPos = transform.position;
        spawnRot = transform.rotation;

        cols = GetComponentsInChildren<Collider>(true);
        rends = GetComponentsInChildren<Renderer>(true);
        toDisableOnDeath = GetComponents<Behaviour>();
    }

    void Update()
    {
        if (isDead || !hpCanvas || !mainCam) return;

        // Hp바 위치 머리 위로 고정
        hpCanvas.transform.position = transform.position + Vector3.up * 1f;

        // 카메라와의 거리
        var dist = Vector3.Distance(transform.position, mainCam.transform.position);

        // 일정 거리 이내면 보이게, 일정 거리가 벗어나면 숨김
        hpCanvas.enabled = dist < visibleDistance;

        // 항상 카메라 방향 바라보게
        if (hpCanvas.enabled)
        {
            Vector3 fwd = (hpCanvas.transform.position - mainCam.transform.position).normalized;
            hpCanvas.transform.forward = fwd;
        }
    }

    public void ApplyDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (isDead) return;

        hp -= amount;

        // 맞은 위치 확인용 (나중에 삭제)
        Debug.DrawRay(hitPoint, hitNormal * 0.2f, Color.red, 0.5f);

        // Hp 비율로 fill 크기 조절
        if (hpFill)
            hpFill.fillAmount = Mathf.Clamp01(hp / maxHp);

        if (hp <= 0f)
        {
            StartCoroutine(RespawnRoutine());  // 리스폰
        }
    }

    IEnumerator RespawnRoutine()
    {
        isDead = true;

        if(hpCanvas) hpCanvas.enabled = false;
        foreach (var c in cols) c.enabled = false;
        foreach (var r in rends) r.enabled = false;
        foreach (var b in toDisableOnDeath)
        {
            if (b == this || b is Transform) continue;
        }

        yield return new WaitForSeconds(respawnDelay);

        transform.position = spawnPos;
        transform.rotation = spawnRot;
        hp = maxHp;
        if (hpFill) hpFill.fillAmount = 1f;

        foreach (var c in cols) c.enabled = true;
        foreach (var r in rends) r.enabled = true;
        if (hpCanvas) hpCanvas.enabled = true;

        isDead = false;
    }
}
