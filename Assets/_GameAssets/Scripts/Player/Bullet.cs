using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Flight")]
    [SerializeField] private float speed = 28f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float radius = 0.12f;
    [SerializeField] private bool destroyOnNonEnemyHit = true;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    [Header("Debug")]
    [SerializeField] private bool drawDebug = false;

    [Header("Mask")]
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Collision")]
    [SerializeField] private float verticalPadding = 0.5f;

    private Vector3 dir = Vector3.forward;
    private Vector3 prevPos;
    private float deathAt;
    private bool initialized;

    private void Awake()
    {
        if (hitMask.value == 0)
            hitMask = ~LayerMask.GetMask("Player", "Ignore Raycast");
    }

    public void Fire(Vector3 direction)
    {
        dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : transform.forward;
        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        deathAt = Time.time + lifetime;
        prevPos = transform.position;
        initialized = true;
    }

    private void FixedUpdate()
    {
        if (!initialized)
            Fire(transform.forward);

        if (Time.time >= deathAt) { Destroy(gameObject); return; }

        float dt = Time.fixedDeltaTime;
        Vector3 start = transform.position;
        Vector3 step = dir * speed * dt;
        Vector3 next = start + step;

        float halfPad = Mathf.Max(0f, verticalPadding) * 0.5f;
        Vector3 startA = start + Vector3.up * (-halfPad);
        Vector3 startB = start + Vector3.up * (halfPad);

        // 1) İçinde başlama kontrolü
        var overlaps = Physics.OverlapCapsule(startA, startB, radius, hitMask, QueryTriggerInteraction.Collide);
        for (int i = 0; i < overlaps.Length; i++)
        {
            if (!overlaps[i]) continue;
            var enemy0 = overlaps[i].GetComponentInParent<EnemyController>();
            if (enemy0)
            {
                enemy0.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            // 🔥 BossController desteği
            var boss0 = overlaps[i].GetComponentInParent<BossController>();
            if (boss0)
            {
                boss0.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }

        // 2) Adım arası hat taraması (CapsuleCast)
        if (Physics.CapsuleCast(startA, startB, radius, dir, out RaycastHit hit, step.magnitude,
                       hitMask, QueryTriggerInteraction.Collide))
        {
            var enemy = hit.collider ? hit.collider.GetComponentInParent<EnemyController>() : null;
            if (enemy)
            {
                enemy.TakeDamage(damage);
                if (drawDebug) Debug.DrawLine(start, hit.point, Color.green, 0.1f);
                Destroy(gameObject);
                return;
            }

            // 🔥 BossController desteği
            var boss = hit.collider ? hit.collider.GetComponentInParent<BossController>() : null;
            if (boss)
            {
                boss.TakeDamage(damage);
                if (drawDebug) Debug.DrawLine(start, hit.point, Color.magenta, 0.1f);
                Destroy(gameObject);
                return;
            }

            else if (destroyOnNonEnemyHit)
            {
                if (drawDebug) Debug.DrawLine(start, hit.point, Color.red, 0.1f);
                Destroy(gameObject);
                return;
            }
        }

        // 3) Hedef pozisyonda son kontrol
        Vector3 nextA = next + Vector3.up * (-halfPad);
        Vector3 nextB = next + Vector3.up * (halfPad);
        var overlapsNext = Physics.OverlapCapsule(nextA, nextB, radius, hitMask, QueryTriggerInteraction.Collide);
        for (int i = 0; i < overlapsNext.Length; i++)
        {
            if (!overlapsNext[i]) continue;
            var enemy1 = overlapsNext[i].GetComponentInParent<EnemyController>();
            if (enemy1)
            {
                enemy1.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            // 🔥 BossController desteği
            var boss1 = overlapsNext[i].GetComponentInParent<BossController>();
            if (boss1)
            {
                boss1.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }

        // 4) İlerlet
        if (drawDebug)
        {
            Debug.DrawLine(start, next, Color.yellow, 0.1f);
            Debug.DrawLine(startA, startB, Color.cyan, 0.1f);
            Debug.DrawLine(nextA, nextB, Color.cyan, 0.1f);
        }

        transform.position = next;
        prevPos = next;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (speed < 0f) speed = 0f;
        if (lifetime < 0f) lifetime = 0f;
        if (radius < 0.01f) radius = 0.01f;
        if (damage < 1) damage = 1;
    }
#endif
}
