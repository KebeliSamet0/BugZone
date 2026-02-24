using UnityEngine;

public enum EnemyMoveType { Straight, Zigzag }

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private int touchPenalty = 5;

    [Header("Movement")]
    [SerializeField] private EnemyMoveType moveType = EnemyMoveType.Straight;
    [SerializeField] private float moveSpeed = 3.4f;
    [SerializeField] private float zigzagAmplitude = 1.5f;
    [SerializeField] private float zigzagFrequency = 2f;
    [SerializeField] private float spawnIdleTime = 0.35f;

    [Header("Animation (opsiyonel)")]
    [SerializeField] private string isMovingParam = "IsMoving";
    [SerializeField] private string dieTriggerParam = "Die";
    [SerializeField] private float deathCleanupDelay = 1.0f;

    [Header("Refs")]
    [SerializeField] private Transform player;
    [SerializeField] private string playerTag = "Player";

    private int hp;
    private Rigidbody rb;
    private Collider col;
    private Animator anim;
    private bool isDead;
    private bool canMove;
    private float zigzagPhase;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        anim = GetComponentInChildren<Animator>();

        // ✅ Gerçek fiziksel hareket için
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;

        // ❌ Trigger kapalı (fizik çarpışma)
        col.isTrigger = false;

        hp = maxHealth;
        zigzagPhase = Random.Range(0f, Mathf.PI * 2f);
        canMove = false;
    }

    private void Start()
    {
        if (!player)
        {
            var p = GameObject.FindGameObjectWithTag(playerTag);
            if (p) player = p.transform;
        }

        if (spawnIdleTime > 0f)
            Invoke(nameof(EnableMove), spawnIdleTime);
        else
            canMove = true;

        SetMoving(false);
    }

    private void EnableMove() => canMove = true;

    private void FixedUpdate()
    {
        if (isDead || !canMove || !player) return;

        // hedef yön
        Vector3 to = (player.position - transform.position);
        to.y = 0f;
        if (to.sqrMagnitude < 0.01f) return;

        Vector3 dir = to.normalized;

        // hareket vektörü
        Vector3 vel = dir * moveSpeed;
        if (moveType == EnemyMoveType.Zigzag)
        {
            Vector3 right = Vector3.Cross(Vector3.up, dir);
            float wave = Mathf.Sin(Time.time * Mathf.PI * 2f * zigzagFrequency + zigzagPhase);
            vel += right * (wave * zigzagAmplitude);
        }

        // ✅ fiziksel hareket — AddForce
        rb.AddForce((vel - rb.linearVelocity) * 5f, ForceMode.Acceleration);

        // animasyon yön
        if (anim && HasParam(anim, isMovingParam, AnimatorControllerParameterType.Bool))
            anim.SetBool(isMovingParam, vel.sqrMagnitude > 0.05f);

        // yönü oyuncuya çevir
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, 360f * Time.fixedDeltaTime);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        hp -= amount;
        if (hp <= 0) Die(giveScore: true);
    }

    private void Die(bool giveScore)
    {
        if (isDead) return;
        isDead = true;

        if (giveScore) ScoreManager.I?.AddScore(scoreValue);

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        if (col) col.enabled = false;

        if (anim && HasParam(anim, dieTriggerParam, AnimatorControllerParameterType.Trigger))
            anim.SetTrigger(dieTriggerParam);
        SetMoving(false);

        Destroy(gameObject, deathCleanupDelay);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;
        if (collision.collider.CompareTag(playerTag))
        {
            Debug.Log($"[Enemy] Player temas etti: -{touchPenalty} puan");
            ScoreManager.I?.AddScore(-touchPenalty);
            Die(giveScore: false);
        }
    }

    private void SetMoving(bool value)
    {
        if (anim && HasParam(anim, isMovingParam, AnimatorControllerParameterType.Bool))
            anim.SetBool(isMovingParam, value);
    }

    private static bool HasParam(Animator animator, string name, AnimatorControllerParameterType type)
    {
        foreach (var p in animator.parameters)
            if (p.type == type && p.name == name)
                return true;
        return false;
    }
}
