using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.InputSystem;

public class HitscanGun : MonoBehaviour
{
    [Header("Refs")]
    public Camera cam;         // 1인칭 카메라
    public Transform muzzle;   // 총구

    [Header("Fire Settings")]
    public float damage = 20f;         // 데미지
    public float range = 120f;         // 사거리
    public float fireRate = 10f;       // 초당 발사 수
    public float hipfireSpread = 0.6f; // 탄 퍼짐

    [Header("FX")]
    public LayerMask hitMask = ~0;          // 총알에 맞는 레이어
    public ParticleSystem muzzleFlash;      // 총구 파티클

    [Tooltip("오브젝트 풀")]
    public HitscanObjectPool hitscanPool;

    [Header("Ammo Settings")]
    public int magazineSize = 30;   // 탄창 용량
    public int ammoInMag = 30;      // 현재 탄창
    public float reloadTime = 1.5f; // 장전 시간
    public bool autoReloadOnEmpty = true;

    private bool isFiring;
    private bool isReloading;
    private float fireCooldown;

    void Awake()
    {
        if (!cam) cam = Camera.main;

        // 자기 자신(Player) 맞지 않게
        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer >= 0) hitMask &= ~(1 << playerLayer);

        ammoInMag = Mathf.Clamp(ammoInMag, 0, magazineSize);
    }

    void Update()
    {
        // 입력 (좌클릭: 유지 = 연사, 탭 = 단발)
        if (Mouse.current != null)
        {
            isFiring = Mouse.current.leftButton.isPressed;
        }

        // 장전 키 (R)
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            TryReload();

        fireCooldown -= Time.deltaTime;
        if (isFiring && fireCooldown <= 0f)
        {
            TryFireOnce();
            fireCooldown = 1f / Mathf.Max(1f, fireRate);
        }
    }
    
    void TryFireOnce()
    {
        // 탄이 없으면 장전
        if (ammoInMag <= 0f)
        {
            if (autoReloadOnEmpty) TryReload();
            return;
        }

        ammoInMag--;          // 탄 1발 사용
        FireOnce();   // 실제 사격 연출

        // 사격 직후 탄 없으면 자동 장전
        if (ammoInMag <= 0 && autoReloadOnEmpty)
            TryReload();
    }

    void FireOnce()
    {
        if (muzzleFlash) muzzleFlash.Play();

        Quaternion spread =
            Quaternion.Euler(Random.Range(-hipfireSpread, hipfireSpread),
                             Random.Range(-hipfireSpread, hipfireSpread), 0f);

        Vector3 rayorigin = cam.transform.position;
        Vector3 raydir = spread * cam.transform.forward;

        // 시작점은 총구로 향하게
        Vector3 tracerStart = muzzle ? muzzle.position + muzzle.forward * 0.8f + muzzle.up * 0.07f
            : cam.transform.position + cam.transform.forward * 0.1f;

        Vector3 endPoint = rayorigin + raydir * range;

        if (Physics.Raycast(rayorigin, raydir, out var hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            endPoint = hit.point; // 트레이서는 실제 맞은 지점까지
            Debug.DrawRay(hit.point,endPoint, Color.red, 0.5f);

            // 데미지
            var dmg = hit.collider.GetComponent<IDamageable>();
            if (dmg != null) dmg.ApplyDamage(damage, hit.point, hit.normal);
        }

        // 총알은 총구 -> 명중지점
        if (hitscanPool)
        {
            var trObj = hitscanPool.Get();
            var tracer = trObj.GetComponent<Tracer>();
            if (tracer != null) tracer.Play(tracerStart, endPoint, 0.06f); // 조금 더 길게
            StartCoroutine(ReturnAfter(trObj, 0.08f, hitscanPool));
        }
    }

    void TryReload()
    {
        if (isReloading) return;
        if (ammoInMag >= magazineSize) return;
        StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);
        ammoInMag = magazineSize;
        isReloading = false;
    }
    IEnumerator ReturnAfter(GameObject go, float t, HitscanObjectPool pool)
    {
        yield return new WaitForSeconds(t);
        pool.Return(go);
    }
}
