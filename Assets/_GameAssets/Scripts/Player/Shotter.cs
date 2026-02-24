using UnityEngine;

public class Shotter : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Transform muzzle;        // Player/Muzzle
    [SerializeField] private GameObject bulletPrefab; // Prefabs/Bullet
    [SerializeField] private LayerMask groundMask;

    [Header("Fire")]
    [SerializeField] private float fireRate = 8f;     // sn başına mermi
    [SerializeField] private float aimMaxDistance = 100f;

    private float fireCooldown;

    private void Awake()
    {
        // Eğer PlayerController bu GameObject'te varsa, ateş PlayerController tarafından yönetiliyor say ve bu bileşeni devre dışı bırak.
        if (GetComponent<PlayerController>())
        {
            enabled = false;
        }
    }

    private void Update()
    {
        fireCooldown -= Time.deltaTime;

        if (enabled && Input.GetMouseButton(0) && fireCooldown <= 0f) // LMB basılıyken tarayabilir
        {
            if (TryGetAimPoint(out Vector3 aimPoint))
            {
                Vector3 dir = (aimPoint - muzzle.position).normalized;

                GameObject b = Instantiate(bulletPrefab, muzzle.position, Quaternion.LookRotation(dir));
                if (b.TryGetComponent(out Bullet bullet))
                    bullet.Fire(dir);

                fireCooldown = 1f / fireRate;
            }
        }
    }

    private bool TryGetAimPoint(out Vector3 point)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, aimMaxDistance, groundMask, QueryTriggerInteraction.Ignore))
        {
            point = hit.point;
            return true;
        }
        point = muzzle.position + transform.forward * 5f;
        return false;
    }
}
