using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [Header("Damage")]
    public float directDamage = 20f;
    public float splashDamage = 50f;
    public float radius = 4.5f;
    public LayerMask damageMask = ~0;

    [Header("Life")]
    public float maxLife = 4f;
    public GameObject explosionVFX;
   
    Rigidbody rb;
    Collider col;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        col.isTrigger = false;
    }

    private void OnEnable()
    {
        Invoke(nameof(Explode), maxLife);
    }

    void FixedUpdate()
    {
        if (rb && rb.velocity.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(rb.velocity.normalized, Vector3.up);
    }

    private void OnTriggerEnter(Collider other)
    {
        var dmg = other.GetComponentInParent<IDamageable>();
        if (dmg != null)
            dmg.ApplyDamage(directDamage, transform.position, Vector3.up);

        Explode();
    }

    void Explode()
    {
        CancelInvoke();

        Vector3 center = transform.position;

        var cols = Physics.OverlapSphere(center, radius, damageMask, QueryTriggerInteraction.Ignore);
        foreach (var c in cols)
        {
            var d = c.GetComponentInParent<IDamageable>();
            if (d == null) continue;

            float dist = Vector3.Distance(center, c.ClosestPoint(center));
            float t = Mathf.InverseLerp(radius, 0f, dist);
            float amount = Mathf.Lerp(0f, splashDamage, t);
            if (amount > 0f) d.ApplyDamage(amount, center, (c.transform.position - center).normalized);
        }

        if (explosionVFX) Instantiate(explosionVFX, center, Quaternion.identity);
        Destroy(gameObject);
    }
}
