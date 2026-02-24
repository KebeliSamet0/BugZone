using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 80f;
    [SerializeField] private bool cameraRelative = true;

    [Header("Rotation / Aiming")]
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float aimMaxDistance = 80f;
    [SerializeField] private LayerMask groundMask = ~0;

    [Header("Weapon / Firing")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float fireRate = 0.15f;

    [Header("Audio")]
    [SerializeField] private AudioClip fireClip;
    [Range(0f, 1f)][SerializeField] private float fireVolume = 0.9f;

    [Header("Animator Params")]
    [SerializeField] private string isMovingParam = "isMoving";
    [SerializeField] private string isFiringParam = "isFiring";
    [SerializeField] private string upperBodyLayerName = "UpperBody";
    [SerializeField] private float upperBodyBlendSpeed = 10f;

    [Header("Movement Bounds (X/Z)")]
    [SerializeField] private float minX = -10f;
    [SerializeField] private float maxX = 10f;
    [SerializeField] private float minZ = -10f;
    [SerializeField] private float maxZ = 10f;

    private Rigidbody rb;
    private Animator anim;
    private Camera cam;
    private AudioSource audioSource;

    private int upperLayer = -1;
    private Vector3 inputRaw;
    private Vector3 targetVel;
    private Vector3 currentVel;
    private float nextFireTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        cam = Camera.main;
        audioSource = GetComponent<AudioSource>();

        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.isKinematic = false;

        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;

        upperLayer = anim.GetLayerIndex(upperBodyLayerName);
        if (upperLayer >= 0) anim.SetLayerWeight(upperLayer, 0f);

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        inputRaw = new Vector3(h, 0f, v);
        if (inputRaw.sqrMagnitude > 1f) inputRaw.Normalize();

        Vector3 moveDir = inputRaw;
        if (cameraRelative && cam)
        {
            Vector3 f = cam.transform.forward; f.y = 0f; f.Normalize();
            Vector3 r = cam.transform.right; r.y = 0f; r.Normalize();
            moveDir = (f * v + r * h);
            if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();
        }

        bool moving = moveDir.sqrMagnitude > 0.0001f;
        SetBoolSafe(isMovingParam, moving);
        targetVel = moveDir * moveSpeed;

        if (TryGetAimPoint(out Vector3 aimPoint))
        {
            Vector3 lookDir = aimPoint - transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
        }

        bool fireHeld = Input.GetButton("Fire1");
        SetBoolSafe(isFiringParam, fireHeld);

        if (upperLayer >= 0)
        {
            float target = fireHeld ? 1f : 0f;
            float w = Mathf.MoveTowards(anim.GetLayerWeight(upperLayer),
                                        target, upperBodyBlendSpeed * Time.deltaTime);
            anim.SetLayerWeight(upperLayer, w);
        }

        if (fireHeld && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        float step = (targetVel.sqrMagnitude > 0.0001f) ? acceleration : deceleration;
        currentVel = Vector3.MoveTowards(currentVel, targetVel, step * Time.fixedDeltaTime);

        Vector3 vel = rb.linearVelocity;
        vel.x = currentVel.x;
        vel.z = currentVel.z;
        vel.y = 0f;
        rb.linearVelocity = vel;

        // 🔹 Pozisyonu sınırla
        Vector3 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        rb.position = pos;
    }

    private void Shoot()
    {
        if (!muzzlePoint || !bulletPrefab) return;

        Vector3 dir;
        if (TryGetAimPoint(out Vector3 aimPoint))
        {
            dir = (aimPoint - muzzlePoint.position);
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) dir = transform.forward;
            else dir.Normalize();
        }
        else dir = transform.forward;

        var go = Instantiate(bulletPrefab, muzzlePoint.position, Quaternion.LookRotation(dir, Vector3.up));
        if (go.TryGetComponent(out Bullet b)) b.Fire(dir);

        if (fireClip != null && audioSource != null)
            audioSource.PlayOneShot(fireClip, fireVolume);
    }

    private bool TryGetAimPoint(out Vector3 point)
    {
        if (cam != null)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, aimMaxDistance, groundMask, QueryTriggerInteraction.Ignore))
            {
                point = hit.point; return true;
            }
            Plane plane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));
            if (plane.Raycast(ray, out float enter))
            {
                point = ray.GetPoint(enter); return true;
            }
        }
        point = transform.position + transform.forward * 2f;
        return false;
    }

    private void SetBoolSafe(string param, bool value)
    {
        if (HasParam(anim, param, AnimatorControllerParameterType.Bool))
            anim.SetBool(param, value);
    }

    private static bool HasParam(Animator animator, string name, AnimatorControllerParameterType type)
    {
        foreach (var p in animator.parameters)
            if (p.type == type && p.name == name) return true;
        return false;
    }
}
