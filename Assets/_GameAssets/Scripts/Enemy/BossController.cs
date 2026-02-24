using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Collider))]
public class BossController : MonoBehaviour
{
    [Header("Boss Ayarları")]
    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private int maxHealth = 50;

    [Header("Skor Ayarları")]
    [SerializeField] private int touchPenalty = 10;
    [SerializeField] private int bossKillReward = 100;

    [Header("Ses Ayarları")]
    [SerializeField] private AudioClip loopSound;
    [SerializeField] private AudioClip danceMusic;

    private Animator anim;
    private Rigidbody rb;
    private AudioSource audioSource;
    private int currentHealth;
    private bool isDead = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;

        // Player otomatik bul
        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        // Kinematic + yer çekimi kapalı: transform ile hareket edeceğiz
        rb.useGravity = false;
        rb.isKinematic = true;

        // Loop sesi
        if (loopSound != null)
        {
            audioSource.clip = loopSound;
            audioSource.loop = true;
            audioSource.volume = 0.7f;
            audioSource.Play();
        }
    }

    private void Update()
    {
        if (player == null) return;

        // Yumuşak bakış (yalnızca yatay)
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }

        if (isDead) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // Yakınsa dur, uzaksa yaklaş
        if (distance > minDistance && distance < detectionRange)
        {
            Vector3 moveTarget = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
            moveTarget.y = 0f; // zemine sabitle
            transform.position = moveTarget;
            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }

        // Ek güvenlik: Y sabit tut
        Vector3 pos = transform.position;
        pos.y = 0f;
        transform.position = pos;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log("Boss hasar aldı! Kalan can: " + currentHealth);

        if (currentHealth <= 0)
        {
            StartCoroutine(DanceSequence());
        }
    }

    private IEnumerator DanceSequence()
    {
        isDead = true;

        // Tamamen dur
        if (rb != null)
        {
            // Kinematic olduğumuz için velocity set ETMİYORUZ
            rb.isKinematic = true;
        }

        moveSpeed = 0f;
        anim.SetBool("isMoving", false);
        anim.SetBool("isDancing", true);

        // Sesler
        if (audioSource.isPlaying) audioSource.Stop();
        if (danceMusic != null) AudioSource.PlayClipAtPoint(danceMusic, transform.position);

        // Skor ödülü (tek sefer)
        if (ScoreManager.I != null)
        {
            ScoreManager.I.AddScore(bossKillReward);
            Debug.Log("Boss öldü, skor eklendi: +" + bossKillReward);
        }

        // Hemen sonuç ekranını aç (Diploma)
        var diploma = SafeFindDiploma();
        if (diploma) diploma.Show();

        // 10 sn sonra ana menüye dön (ReturnToMenu varsa onu kullan)
        var rtm = SafeFindReturnToMenu();
        if (rtm) rtm.ReturnWithDelay(10f);

        yield break;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Player"))
        {
            if (ScoreManager.I != null)
            {
                ScoreManager.I.AddScore(-touchPenalty);
                Debug.Log("Boss oyuncuya değdi! Puan düşüşü: -" + touchPenalty);
            }
        }
    }

    // --- Güvenli bulucular (uyarı vermez) ---
    private DiplomaUI SafeFindDiploma()
    {
#if UNITY_2023_1_OR_NEWER
        return FindFirstObjectByType<DiplomaUI>(FindObjectsInactive.Include);
#else
        return FindObjectOfType<DiplomaUI>(true);
#endif
    }

    private ReturnToMenu SafeFindReturnToMenu()
    {
#if UNITY_2023_1_OR_NEWER
        return FindFirstObjectByType<ReturnToMenu>(FindObjectsInactive.Include);
#else
        return FindObjectOfType<ReturnToMenu>(true);
#endif
    }
}
