using System.Collections.Generic;
using UnityEngine;

public class CPetEmotion : MonoBehaviour
{
    [Header("드래그")]
    [SerializeField] private CPetDrag _petDrag;

    [Header("효과")]
    [SerializeField] private SpriteRenderer _effectPrefab;
    [SerializeField] private Sprite _good;
    [SerializeField] private Sprite _bad;

    [Header("풀")]
    [SerializeField, Min(1)] private int _poolSize = 20;

    [Header("생성")]
    [SerializeField, Min(0.01f)] private float _spawnInterval = 0.1f;
    [SerializeField] private Vector2 _spawnOffset = new Vector2(0f, 0.3f);
    [SerializeField, Min(0f)] private float _spawnRadius = 0.15f;

    [Header("이동 및 수명")]
    [SerializeField, Min(0.01f)] private float _lifeTime = 0.8f;
    [SerializeField, Min(0f)] private float _riseSpeed = 0.8f;

    private class SEmotion
    {
        public SpriteRenderer Renderer;
        public Color OriginalColor;
        public float EndTime;
        public float Duration;
    }


    private readonly Queue<SEmotion> _pool = new Queue<SEmotion>();           // 사용 가능한 효과
    private readonly Queue<SEmotion> _activeEmotions = new Queue<SEmotion>(); // 활성 효과

    private ECondition _condition;
    private Vector2 _worldPos;

    private float _spawnTimer;


    private void Awake()
    {
        CreatePool();
    }

    private void OnEnable()
    {
        if (_petDrag != null)
        {
            _petDrag.OnEmotion += SetEmotion;
        }
    }

    private void OnDisable()
    {
        if (_petDrag != null)
        {
            _petDrag.OnEmotion -= SetEmotion;
        }

        _condition = ECondition.None;
        _spawnTimer = 0f;

        ClearEffects();
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        if (deltaTime <= 0f)
        {
            return;
        }

        UpdateEffects(deltaTime);
        UpdateEmission(deltaTime);
    }


    // 효과를 미리 생성하고 대기 큐에 보관
    private void CreatePool()
    {
        if (_effectPrefab == null)
        {
            Debug.LogWarning("생성할 프리팹이 없습니다");
            return;
        }

        for (int i = 0; i < _poolSize; i++)
        {
            SpriteRenderer renderer = Instantiate(_effectPrefab, transform);

            renderer.gameObject.SetActive(false);

            SEmotion emotion = new SEmotion
            {
                Renderer = renderer,
                OriginalColor = renderer.color
            };

            _pool.Enqueue(emotion);
        }
    }

    // 드래그 판정과 최신 마우스 위치 수신
    private void SetEmotion(ECondition condition, Vector2 worldPos)
    {
        _condition = condition;
        _worldPos = worldPos;
    }

    // 판정이 유지되는 동안 일정 간격으로 생성
    private void UpdateEmission(float deltaTime)
    {
        if (_condition == ECondition.None)
        {
            return;
        }

        _spawnTimer -= deltaTime;

        if (_spawnTimer > 0f)
        {
            return;
        }

        SpawnEmotion();

        _spawnTimer = _spawnInterval;
    }

    // 대기 큐에서 꺼내 활성 큐로 이동
    private void SpawnEmotion()
    {
        if (_pool.Count == 0)
        {
            return;
        }

        Sprite sprite;

        switch (_condition)
        {
            case ECondition.True:
                sprite = _good;
                break;

            case ECondition.False:
                sprite = _bad;
                break;

            default:
                return;
        }

        if (sprite == null)
        {
            return;
        }

        SEmotion emotion = _pool.Dequeue();

        Vector2 Pos = _worldPos + _spawnOffset + Random.insideUnitCircle * _spawnRadius;

        emotion.Renderer.transform.position = new Vector3(Pos.x, Pos.y, 0);

        emotion.Renderer.sprite = sprite;
        emotion.Renderer.color = emotion.OriginalColor;

        emotion.Duration = _lifeTime;
        emotion.EndTime = Time.time + emotion.Duration;

        _activeEmotions.Enqueue(emotion);

        emotion.Renderer.gameObject.SetActive(true);
    }

    private void UpdateEffects(float deltaTime)
    {
        // 동일한 수명이므로 생성 순서대로 반환
        while (_activeEmotions.Count > 0 && Time.time >= _activeEmotions.Peek().EndTime)
        {
            Release(_activeEmotions.Dequeue());
        }

        // 남아 있는 효과의 이동과 투명도 처리
        foreach (SEmotion emotion in _activeEmotions)
        {
            emotion.Renderer.transform.position += Vector3.up * (_riseSpeed * deltaTime);

            float remainingRate = Mathf.Clamp01((emotion.EndTime - Time.time) / emotion.Duration);

            Color color = emotion.OriginalColor;
            color.a *= remainingRate;

            emotion.Renderer.color = color;
        }
    }

    // 비활성화하고 대기 큐로 반환
    private void Release(SEmotion emotion)
    {
        emotion.Renderer.gameObject.SetActive(false);

        _pool.Enqueue(emotion);
    }

    // 모든 활성 효과 반환
    private void ClearEffects()
    {
        while (_activeEmotions.Count > 0)
        {
            Release(_activeEmotions.Dequeue());
        }
    }
}