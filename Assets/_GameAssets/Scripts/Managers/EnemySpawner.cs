using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefab Lists")]
    [SerializeField] private List<EnemyController> straightPrefabs = new List<EnemyController>();
    [SerializeField] private List<EnemyController> zigzagPrefabs = new List<EnemyController>();

    [Header("Boss Prefab List")]
    [SerializeField] private List<BossController> bossPrefabs = new List<BossController>();

    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Enemy Ring (random distance)")]
    [SerializeField] private float enemyMinRadius = 12f;
    [SerializeField] private float enemyMaxRadius = 16f;

    [Header("Boss Distance (single radius)")]
    [SerializeField] private float bossRadius = 14f;

    [Header("Mix (Straight vs Zigzag)")]
    [Range(0f, 1f)]
    [SerializeField] private float zigzagChance = 0.10f; // %10 zigzag, %90 straight

    [Header("Spawn Aids")]
    [SerializeField] private bool facePlayerOnSpawn = true;
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundProbeHeight = 30f;

    // 🔹 Ses efektleri
    [Header("Spawn Sound")]
    [SerializeField] private AudioClip spawnClip;          // spawn sesi
    [Range(0f, 1f)][SerializeField] private float spawnVolume = 0.8f;

    private AudioSource audioSource;
    private int spawnCount = 0; // ilk spawn’da ses çalmamak için sayaç

    // ------------------ PUBLIC API ------------------

    public IEnumerator SpawnWave(int count, float delay)
    {
        EnsureRefs();

        for (int i = 0; i < count; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(Mathf.Max(0.01f, delay));
        }
    }

    public EnemyController SpawnEnemy()
    {
        EnsureRefs();

        bool wantZigzag = Random.value < zigzagChance;
        EnemyController prefab = null;

        if (wantZigzag && zigzagPrefabs.Count > 0)
            prefab = PickRandom(zigzagPrefabs);
        else if (!wantZigzag && straightPrefabs.Count > 0)
            prefab = PickRandom(straightPrefabs);
        else
        {
            if (straightPrefabs.Count > 0) prefab = PickRandom(straightPrefabs);
            else if (zigzagPrefabs.Count > 0) prefab = PickRandom(zigzagPrefabs);
        }

        if (!prefab)
        {
            Debug.LogError("[EnemySpawner] Uygun enemy prefab bulunamadı. (Listeleri doldurun)");
            return null;
        }

        var (pos, rot) = SampleRingPose(player.position, enemyMinRadius, enemyMaxRadius);
        var enemy = Instantiate(prefab, pos, rot);

        if (facePlayerOnSpawn && player)
        {
            Vector3 dir = (player.position - enemy.transform.position);
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
                enemy.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }

        PlaySpawnSound(pos);
        return enemy;
    }

    public BossController SpawnBoss()
    {
        EnsureRefs();

        if (bossPrefabs == null || bossPrefabs.Count == 0)
        {
            Debug.LogError("[EnemySpawner] bossPrefabs boş. (En az 1 boss prefab ekleyin)");
            return null;
        }

        var bossPrefab = PickRandom(bossPrefabs);
        var (pos, rot) = SampleRingPose(player.position, bossRadius, bossRadius);

        if (facePlayerOnSpawn && player)
            rot = Quaternion.LookRotation((player.position - pos).normalized, Vector3.up);

        var boss = Instantiate(bossPrefab, pos, rot);
        PlaySpawnSound(pos);

        return boss;
    }

    // ------------------ HELPERS ------------------

    private void PlaySpawnSound(Vector3 position)
    {
        spawnCount++;
        if (spawnCount <= 1) return; // 🔇 ilk spawn'da ses çalma

        if (spawnClip)
            AudioSource.PlayClipAtPoint(spawnClip, position, spawnVolume);
    }

    private T PickRandom<T>(List<T> list) where T : Object
    {
        if (list == null || list.Count == 0) return null;
        int i = Random.Range(0, list.Count);
        return list[i];
    }

    private (Vector3, Quaternion) SampleRingPose(Vector3 center, float rMin, float rMax)
    {
        float r = (Mathf.Approximately(rMin, rMax)) ? rMin : Random.Range(rMin, rMax);
        float a = Random.Range(0f, Mathf.PI * 2f);
        Vector3 candidate = center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;

        Vector3 top = candidate + Vector3.up * groundProbeHeight;
        if (Physics.Raycast(top, Vector3.down, out var hit, groundProbeHeight * 2f, groundMask))
            candidate = hit.point;

        return (candidate, Quaternion.identity);
    }

    private void EnsureRefs()
    {
        if (!player)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (!audioSource)
        {
            audioSource = GetComponent<AudioSource>();
            if (!audioSource) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (player)
        {
            UnityEditor.Handles.color = new Color(1, 1, 1, 0.18f);
            UnityEditor.Handles.DrawWireDisc(player.position, Vector3.up, enemyMinRadius);
            UnityEditor.Handles.DrawWireDisc(player.position, Vector3.up, enemyMaxRadius);

            UnityEditor.Handles.color = new Color(0.3f, 0.8f, 1f, 0.25f);
            UnityEditor.Handles.DrawWireDisc(player.position, Vector3.up, bossRadius);
        }
    }
#endif
}
