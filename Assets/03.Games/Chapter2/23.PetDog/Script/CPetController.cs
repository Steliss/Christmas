using UnityEngine;
using UnityEngine.UI;

public class CPetController : CMiniGame
{
    [Header("쓰다듬기")]
    [SerializeField] private CPetDrag _petDrag;
    [SerializeField, Min(0f)] private float _pettingMultiplier = 1f;

    [Header("강아지")]
    [SerializeField] private SpriteRenderer _petRenderer;
    [SerializeField] private Sprite _defaultSprite;
    [SerializeField] private Sprite _winSprite;
    [SerializeField] private Sprite _lossSprite;

    [Header("쓰다듬기 진행도")]
    [SerializeField] private Image _progressFill;

    private const float _lossGauge = -10f;
    private float _elapsedTime;


    private void OnEnable()
    {
        if( _petDrag == null )
        {
            Debug.LogWarning("_petDrag == null");
            return;
        }

        _petDrag.OnPetting += AddPetting;
    }

    private void OnDisable()
    {
        _petDrag.OnPetting -= AddPetting;
        _petDrag.SetCanPet(false);
    }

    private void Update()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= _gameTime || _currentValue < _lossGauge)
        {
            LossGame();
        }
    }


    public override void StartGame()
    {
        _condition = EGameCondition.Ready;

        _currentValue = 0f;
        UpdateProgress();
        _elapsedTime = 0f;

        _petDrag.SetCanPet(false);

        ChangeSprite(_defaultSprite);

        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready)
        {
            return;
        }

        _condition = EGameCondition.Playing;

        _petDrag.SetCanPet(true);
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;

        _petDrag.SetCanPet(false);

        ChangeSprite(_winSprite);

        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;

        _petDrag.SetCanPet(false);

        ChangeSprite(_lossSprite);

        NotifyGameEnd(false);
    }


    private void AddPetting(float distance)
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _currentValue = Mathf.Min(_currentValue + distance * _pettingMultiplier, _targetValue);
        UpdateProgress();

        if (_currentValue >= _targetValue)
        {
            WinGame();
        }
    }

    private void UpdateProgress()
    {
        _progressFill.fillAmount = Mathf.InverseLerp(_lossGauge, _targetValue, _currentValue);
    }

    private void ChangeSprite(Sprite sprite)
    {
        if (_petRenderer == null || sprite == null)
        {
            Debug.LogWarning("_petRenderer == null");
            return;
        }

        _petRenderer.sprite = sprite;
    }
}
