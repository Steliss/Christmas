using System.Collections.Generic;
using UnityEngine;

public class CSmokeSpawner : MonoBehaviour
{
    [SerializeField] private CSmoke _smokePrefab;
    [SerializeField, Min(0.01f)] private float _spawnInterval = 1f;
    [SerializeField, Min(1)] private int _maxSmokeCount = 5;
    [SerializeField] private float _spawnY = -6f;
    [SerializeField] private float _minSpawnX = -3f;
    [SerializeField] private float _maxSpawnX = 3f;

    // 활성 연기
    private readonly Dictionary<int, CSmoke> _spawnedSmokes = new Dictionary<int, CSmoke>();

    private bool _isSpawning;
    private float _spawnTimer;


    private void Update()
    {
        if (!_isSpawning)
        {
            return;
        }

        _spawnTimer -= Time.deltaTime;

        if (_spawnTimer <= 0f)
        {
            TrySpawnSmoke();
            _spawnTimer = _spawnInterval;
        }
    }

    /// <summary>
    /// 연기 스폰 시작
    /// </summary>
    public void StartSpawning()
    {
        if (_isSpawning || _smokePrefab == null)
        {
            return;
        }

        _isSpawning = true;
        _spawnTimer = _spawnInterval;
        TrySpawnSmoke();
    }

    /// <summary>
    /// 연기 스폰 중단 및 생성된 연기 제거
    /// </summary>
    public void StopSpawning()
    {

        List<CSmoke> smokes = new List<CSmoke>(_spawnedSmokes.Values);

        _isSpawning = false;

        foreach (CSmoke smoke in smokes)
        {
            smoke.Despawn();
        }
    }

    // 연기 스폰
    private void TrySpawnSmoke()
    {
        if (_spawnedSmokes.Count >= _maxSmokeCount)
        {
            return;
        }


        float spawnX = Random.Range(_minSpawnX, _maxSpawnX);
        Vector2 spawnPos = new Vector2(spawnX, _spawnY);

        CSmoke smoke = Instantiate(_smokePrefab, spawnPos, transform.rotation, transform);

        smoke.gameObject.SetActive(true);


        // 관리를 위한 딕셔너리 추가
        _spawnedSmokes.Add(smoke.GetInstanceID(), smoke);

        smoke.Despawning += OnSmokeDespawning;
    }

    // 연기에 대한 이벤트 구독 해제
    private void OnSmokeDespawning(CSmoke smoke)
    {
        smoke.Despawning -= OnSmokeDespawning;
        _spawnedSmokes.Remove(smoke.GetInstanceID());
    }
}