using UnityEngine;

public class CPuzzleGame72 : CMiniGame, IPuzzleDropTarget72
{
    [SerializeField] Texture2D[] _pictures;
    [SerializeField, Range(0f, .4f)] float _snapMargin = .18f;
    [Tooltip("CMouseManager와 같은 직교 카메라를 사용합니다. 비워 두면 Camera.main을 사용합니다.")]
    [SerializeField] Camera _puzzleCamera;

    PuzzleBoard72 _board;
    PuzzleView72 _view;

    bool Playing => _board != null && _condition == EGameCondition.Playing && isActiveAndEnabled;

    void Start()
    {
        if (_condition == EGameCondition.None) StartGame();
    }

    public override void StartGame()
    {
        if (!_puzzleCamera) _puzzleCamera = Camera.main;
        if (!_puzzleCamera || !_puzzleCamera.orthographic)
        {
            Debug.LogError("Puzzle72 시작 실패. 마우스 매니저와 같은 직교 카메라를 지정하세요.", this);
            return;
        }

        if (_pictures == null || _pictures.Length == 0)
        {
            Debug.LogError("Puzzle72 시작 실패. Pictures에 퍼즐 이미지를 등록하세요.", this);
            return;
        }

        var picture = _pictures[Random.Range(0, _pictures.Length)];
        if (!picture)
        {
            Debug.LogError("Puzzle72 시작 실패. Pictures에 비어 있는 항목이 있습니다.", this);
            return;
        }

        _condition = EGameCondition.Ready;
        _targetValue = PuzzleBoard72.Count;
        _currentValue = 0;
        _board = new PuzzleBoard72();
        if (_view == null)
            _view = new PuzzleView72(transform, _puzzleCamera, this);

        _view.SetPicture(picture);
        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready || _board == null) return;
        _condition = EGameCondition.Playing;
        _view.Layout(_board, Playing);
    }

    void OnEnable()
    {
        if (Playing) _view.Layout(_board, true);
    }

    void OnDisable()
    {
        if (_board != null && _condition == EGameCondition.Playing)
            _view.Layout(_board, false);
    }

    void Update()
    {
        if (Playing && _view.NeedsLayout)
            _view.Layout(_board, true);
    }

    // CMouseManager가 선택한 CPuzzlePiece72에서 전달하는 캔버스 로컬 좌표.
    public void Preview(Vector2 center)
    {
        if (!Playing) return;
        _view.Highlight(_view.NearestSlot(center, _board, _snapMargin));
    }

    public void Drop(int index, Vector2 center)
    {
        if (!Playing) return;
        int slot = _view.NearestSlot(center, _board, _snapMargin);
        _board.TryPlace(index, slot);
        _currentValue = _board.Score;
        // 맞춘 조각은 고정하고 틀린 조각은 원래 위치로 돌려보낸다.
        _view.Highlight(-1);
        _view.Arrange(index, _board, true);
        if (_board.Score == PuzzleBoard72.Count) WinGame();
    }

    public void Cancel(int index)
    {
        if (_board == null || _condition != EGameCondition.Playing) return;
        _view.Highlight(-1);
        _view.Arrange(index, _board, Playing);
    }

    public override void WinGame() => Finish(true);
    public override void LossGame() => Finish(false);

    void Finish(bool won)
    {
        if (_board == null || _condition != EGameCondition.Playing) return;
        _condition = won ? EGameCondition.Win : EGameCondition.Loss;
        _view.Layout(_board, false);
        if (won) _view.ShowCompleted();
        NotifyGameEnd(won);
    }
}
