using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner spawner;          // bu spawner v3
    [SerializeField] private Transform player;

    [Header("Wave Settings")]
    [SerializeField] private int startingEnemies = 5;       // ilk dalga
    [SerializeField] private float spawnDelay = 0.6f;       // düşmanlar arası bekleme
    [SerializeField] private int waveCount = 4;             // 3 normal + 1 boss
    [SerializeField] private float waveInterval = 2f;       // dalgalar arası bekleme
    [SerializeField] private float difficultyScale = 1.2f;  // her dalgada artış

    [Header("Loop/Timing")]
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float clearPollInterval = 0.2f;
    [SerializeField] private float hardClearTimeout = 120f;

    [Header("Results (opsiyonel)")]
    [SerializeField] private ResultsUI resultsUI;           // panel (istersen kullan)
    [SerializeField] private float resultsDelayFromDance = 4f;

    private int currentWave = 0;
    private Coroutine loopCo;
    private bool resultsTriggered;

    private void Start()
    {
        if (!spawner)
        {
#if UNITY_2023_1_OR_NEWER
            spawner = Object.FindFirstObjectByType<EnemySpawner>();
#else
            spawner = FindObjectOfType<EnemySpawner>();
#endif
        }
        if (!player)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        loopCo = StartCoroutine(WaveLoop());
    }

    private void OnDisable()
    {
        if (loopCo != null) StopCoroutine(loopCo);
    }

    private IEnumerator WaveLoop()
    {
        yield return new WaitForSeconds(startDelay);

        while (currentWave < waveCount)
        {
            currentWave++;

            // ---- SON WAVE: SADECE BOSS ----
            if (currentWave == waveCount)
            {
                ForceClearAllEnemiesImmediate();  // temizlik
                var boss = spawner.SpawnBoss();   // boss tek uzaklıkta
                if (!boss)
                {
                    Debug.LogError("[WaveManager] Boss spawn edilemedi.");
                    yield break;
                }

                // Not: BossController ölümde/dans başında WaveManager.NotifyBossDanceStarted() çağıracak.
                yield break;
            }

            // ---- Normal wave ----
            int enemiesThisWave = Mathf.Max(1,
                Mathf.CeilToInt(startingEnemies * Mathf.Pow(difficultyScale, currentWave - 1)));

            yield return StartCoroutine(spawner.SpawnWave(enemiesThisWave, spawnDelay));

            // sahne temizlenene kadar bekle
            float t = 0f;
            while (HasAnyEnemies())
            {
                yield return new WaitForSeconds(clearPollInterval);
                t += clearPollInterval;
                if (t >= hardClearTimeout)
                {
                    Debug.LogWarning($"[WaveManager] Wave {currentWave} timeout—devam ediliyor.");
                    break;
                }
            }

            if (currentWave < waveCount)
                yield return new WaitForSeconds(waveInterval);
        }

        loopCo = null;
    }

    // Boss dansı başladığında BossController burayı çağıracak
    public void NotifyBossDanceStarted()
    {
        if (resultsTriggered) return;
        resultsTriggered = true;
        StartCoroutine(ResultsAfterDelay());
    }

    private IEnumerator ResultsAfterDelay()
    {
        yield return new WaitForSeconds(resultsDelayFromDance);
        if (resultsUI) resultsUI.Show();
        else Debug.Log("[WaveManager] ResultsUI yok—Show() atlandı (kendi sonuç sistemini tetikle).");
    }

    // ---------- Helpers ----------
    private bool HasAnyEnemies()
    {
#if UNITY_2023_1_OR_NEWER
        var arr = Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
#else
        var arr = FindObjectsOfType<EnemyController>();
#endif
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] != null && arr[i].isActiveAndEnabled)
                return true;
        return false;
    }

    private void ForceClearAllEnemiesImmediate()
    {
#if UNITY_2023_1_OR_NEWER
        var arr = Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
#else
        var arr = FindObjectsOfType<EnemyController>();
#endif
        for (int i = 0; i < arr.Length; i++)
            if (arr[i]) Destroy(arr[i].gameObject);
    }
}
