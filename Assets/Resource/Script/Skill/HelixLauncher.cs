using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelixLauncher : MonoBehaviour
{
    [Header("Refs")]
    public Camera cam;
    public Transform muzzle;

    [Header("Rocket")]
    public GameObject rocketPrefab;
    public float rocketSpeed = 10f;
    public float cooldown = 1f;
    public float aimMaxDistance = 200f;
    public LayerMask aimMask = ~0;

    float nextReady;

    private void Awake()
    {
        if (!cam) cam = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
            TryFire();
    }

    public void TryFire()
    {
        if (Time.time < nextReady || !rocketPrefab || !cam) return;

        // 1) 카메라에서 조준선으로 레이 쏴서 '목표점' 구하기
        Vector3 originCam = cam.transform.position;
        Vector3 dirCam = cam.transform.forward;
        Vector3 aimPoint = originCam + dirCam * aimMaxDistance;

        if (Physics.Raycast(originCam, dirCam, out var hit, aimMaxDistance, aimMask,
                            QueryTriggerInteraction.Ignore))
            aimPoint = hit.point;

        // 2) 발사 위치/방향: '총구 → 목표점' 방향
        Vector3 firePos = muzzle ? muzzle.position : originCam + dirCam * 0.2f;
        Vector3 fireDir = (aimPoint - firePos).normalized;
        Quaternion rot = Quaternion.LookRotation(fireDir, Vector3.up);

        // 3) 로켓 생성 + 초기 속도
        var go = Instantiate(rocketPrefab, firePos, rot);
        var rb = go.GetComponent<Rigidbody>();
        if (rb) rb.velocity = fireDir * rocketSpeed;

        nextReady = Time.time + cooldown;
    }
}
