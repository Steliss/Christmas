using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CDirtyController : CMiniGame
{
    [SerializeField] private TextMeshProUGUI _text;

    [Header("물건 목록")]
    [SerializeField]
    private List<CCleaningObjectSO> _objectDatas = new();

    [Header("참조")]
    [SerializeField] private CDirtySurface _surface;
    [SerializeField] private CDirtyClean _tool;

    [Header("물건 완료 기준")]
    [Range(1f, 100f)]
    [SerializeField] private float _requiredCleanPercent = 95f;

    private readonly List<CCleaningObjectSO> _availableObjects = new();

    private Vector3 _toolStartLocalPosition;
    private Quaternion _toolStartLocalRotation;

    private CCleaningObjectSO _previousObject;
    private bool _isPrepared;


    private void OnDisable()
    {
        if (_tool != null)
        {
            _tool.SetCanClean(false);
        }

        _isPrepared = false;
    }
    
    private void Awake()
    {
        if (_tool != null)
        {
            _toolStartLocalPosition = _tool.transform.localPosition;
            _toolStartLocalRotation = _tool.transform.localRotation;

            _tool.SetCanClean(false);
        }
    }

    private void Update()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        // 현재 물건을 충분히 닦았다면 완료 처리
        if (_surface.CleanProgress >= _requiredCleanPercent / 100f)
        {
            CompleteObject();
        }
    }

    public override void StartGame()
    {
        _isPrepared = false;
        _condition = EGameCondition.None;

        if (_tool != null)
        {
            _tool.SetCanClean(false);
        }

        if (_surface == null || _tool == null)
        {
            Debug.LogWarning("청소 표면 또는 도구가 없습니다.", this);
            return;
        }

        BuildObjectList();

        if (_availableObjects.Count == 0)
        {
            Debug.LogWarning("사용할 수 있는 물건 SO가 없습니다.", this);
            return;
        }

        _currentValue = 0f;
        _previousObject = null;

        _tool.SetTarget(_surface);

        PrepareNextObject();

        _isPrepared = true;
        _condition = EGameCondition.Ready;

        _text.text = $"현재 닦은 수 {_currentValue} : 목표 개수 {_targetValue}";

        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (!_isPrepared || _condition != EGameCondition.Ready)
        {
            return;
        }

        _condition = EGameCondition.Playing;
        _tool.SetCanClean(true);
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        _isPrepared = false;

        _tool.SetCanClean(false);

        NotifyGameEnd(true);
    }


    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        _isPrepared = false;

        _tool.SetCanClean(false);

        NotifyGameEnd(false);
    }

    // 유효한 SO만 모으고 같은 SO의 중복 등록은 제외
    private void BuildObjectList()
    {
        _availableObjects.Clear();

        foreach (CCleaningObjectSO objectData in _objectDatas)
        {
            if (objectData == null || objectData.ObjectSprite == null)
            {
                continue;
            }

            if (!_availableObjects.Contains(objectData))
            {
                _availableObjects.Add(objectData);
            }
        }
    }

    private void CompleteObject()
    {
        _currentValue += 1f;

        if (_currentValue >= _targetValue)
        {
            WinGame();
            return;
        }

        _text.text = $"현재 닦은 수 {_currentValue} : 목표 개수 {_targetValue}";

        PrepareNextObject();
        _tool.SetCanClean(true);
    }

    private void PrepareNextObject()
    {
        // 기존 드래그를 취소한 뒤 도구 위치 복원
        _tool.SetCanClean(false);

        _tool.transform.localPosition = _toolStartLocalPosition;
        _tool.transform.localRotation = _toolStartLocalRotation;

        CCleaningObjectSO objectData = SelectObject();

        _surface.Initialize(objectData);
        _previousObject = objectData;
    }

    // 두 종류 이상이면 직전 물건을 제외하고 무작위 선택
    private CCleaningObjectSO SelectObject()
    {
        int previousIndex = _availableObjects.IndexOf(_previousObject);
        int nextIndex = Random.Range(0, _availableObjects.Count - 1);

        if (nextIndex >= previousIndex)
        {
            nextIndex++;
        }

        return _availableObjects[nextIndex];
    }
}
