using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CPuzzleGame72 : CMiniGame
{
    const int Columns = 3, Rows = 2, Count = Columns * Rows;
    [SerializeField] Texture2D[] _pictures;
    [SerializeField, Range(0f, .4f)] float _snapMargin = .18f;

    readonly RawImage[] _pieces = new RawImage[Count];
    readonly RawImage[] _slots = new RawImage[Count];
    readonly int[] _order = new int[Count];
    readonly bool[] _placed = new bool[Count];
    readonly Color _empty = new Color32(218, 228, 224, 255);
    RectTransform _canvas;
    RawImage _result;
    Vector2 _cell, _offset;
    float _center, _gap;
    int _height;
    int _drag = -1;
    InputAction _press;

    void OnEnable()
    {
        // 한 프레임 안에 드래그가 끝나도 누른 지점을 유지한다.
        _press = new InputAction(type: InputActionType.Button, binding: "<Mouse>/leftButton");
        _press.performed += context =>
        {
            if (_condition == EGameCondition.Playing)
                Pick(PointerPosition((Mouse)context.control.device));
        };
        _press.Enable();
    }

    void OnDisable()
    {
        _press.Dispose();
        CancelDrag();
    }

    static Vector2 PointerPosition(Mouse mouse) =>
        mouse.position.ReadValue() - new Vector2(Screen.width, Screen.height) * .5f;

    void Start()
    {
        if (_condition == EGameCondition.None) StartGame();
    }

    RawImage Panel(string label, Color color)
    {
        var panel = new GameObject(label, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        panel.transform.SetParent(_canvas, false);
        panel.color = color;
        panel.raycastTarget = false;
        return panel;
    }

    void Build()
    {
        var canvas = new GameObject("Puzzle Canvas", typeof(Canvas)).GetComponent<Canvas>();
        canvas.transform.SetParent(transform, false);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        _canvas = (RectTransform)canvas.transform;
        var background = Panel("Background", new Color32(255, 246, 226, 255)).rectTransform;
        background.anchorMin = Vector2.zero;
        background.anchorMax = Vector2.one;
        background.sizeDelta = Vector2.zero;
        var right = Panel("Board", new Color32(79, 113, 109, 255)).rectTransform;
        right.anchorMin = new Vector2(.5f, 0);
        right.anchorMax = Vector2.one;
        right.sizeDelta = Vector2.zero;
        for (int i = 0; i < Count; i++) _slots[i] = Panel($"Slot {i}", _empty);
        for (int i = 0; i < Count; i++) _pieces[i] = Panel($"Piece {i}", Color.white);
        _result = Panel("Completed picture", Color.white);
    }

    public override void StartGame()
    {
        if (!_canvas) Build();
        _condition = EGameCondition.Ready;
        _targetValue = Count;
        _currentValue = 0;
        _drag = -1;
        var picture = _pictures[Random.Range(0, _pictures.Length)];
        _result.texture = picture;
        _result.enabled = false;
        for (int i = 0; i < Count; i++)
        {
            _placed[i] = false;
            _order[i] = i;
            _pieces[i].enabled = _slots[i].enabled = true;
            _pieces[i].texture = picture;
            // UV의 원점은 왼쪽 아래, 칸 번호는 왼쪽 위부터 시작한다.
            _pieces[i].uvRect = new Rect((i % Columns) / (float)Columns,
                (Rows - 1 - i / Columns) / (float)Rows, 1f / Columns, 1f / Rows);
        }
        for (int i = Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (_order[i], _order[j]) = (_order[j], _order[i]);
        }
        if (IsInOrder())
            (_order[0], _order[1]) = (_order[1], _order[0]);
        Layout();
        PlayingGame();
    }

    bool IsInOrder()
    {
        for (int i = 0; i < Count; i++)
            if (_order[i] != i) return false;
        return true;
    }

    public override void PlayingGame()
    {
        if (_condition == EGameCondition.Ready) _condition = EGameCondition.Playing;
    }

    Vector2 Position(int index, bool right)
    {
        var step = right ? _cell : _cell + Vector2.one * _gap;
        return new Vector2((right ? _center : -_center) + (index % Columns - 1) * step.x,
            (.5f - index / Columns) * step.y);
    }

    void Layout()
    {
        _height = Screen.height;
        _center = Screen.width * .25f;
        float aspect = (float)_result.texture.width / _result.texture.height;
        float width = Mathf.Min(Screen.width * .445f, Screen.height * .78f * aspect);
        _cell = new Vector2(width / Columns, width / aspect / Rows);
        _gap = width * .016f;
        _result.rectTransform.sizeDelta = new Vector2(width, width / aspect) * 1.22f;
        for (int i = 0; i < Count; i++)
        {
            _slots[i].color = _empty;
            _slots[i].rectTransform.sizeDelta = _cell - Vector2.one * (_gap * .35f);
            _slots[i].rectTransform.anchoredPosition = Position(i, true);
            _pieces[i].rectTransform.sizeDelta = _cell;
            ReturnPiece(i);
        }
    }

    void ReturnPiece(int i)
    {
        _pieces[i].rectTransform.anchoredPosition = _placed[i] ? Position(i, true) : Position(_order[i], false);
    }

    void Update()
    {
        if (_center != Screen.width * .25f || _height != Screen.height)
        {
            CancelDrag();
            Layout();
        }
        if (_condition != EGameCondition.Playing || _drag < 0) return;
        var mouse = Mouse.current;
        if (mouse == null) { CancelDrag(); return; }
        Vector2 center = PointerPosition(mouse) + _offset;
        _pieces[_drag].rectTransform.anchoredPosition = center;
        int slot = NearestSlot(center);
        for (int i = 0; i < Count; i++)
            _slots[i].color = i == slot ? new Color32(255, 213, 115, 255) : _empty;
        if (!mouse.leftButton.isPressed) Drop(slot);
    }

    void Pick(Vector2 point)
    {
        for (int i = 0; i < Count; i++)
        {
            var piece = _pieces[i].rectTransform;
            if (_placed[i] || !piece.rect.Contains(point - piece.anchoredPosition)) continue;
            _drag = i;
            _offset = piece.anchoredPosition - point;
            piece.SetAsLastSibling();
            return;
        }
    }

    int NearestSlot(Vector2 center)
    {
        int nearest = -1;
        float best = float.PositiveInfinity;
        for (int i = 0; i < Count; i++)
        {
            if (_placed[i]) continue;
            Vector2 delta = center - Position(i, true);
            if (Mathf.Abs(delta.x) > _cell.x * (.5f + _snapMargin) ||
                Mathf.Abs(delta.y) > _cell.y * (.5f + _snapMargin)) continue;
            if (delta.sqrMagnitude >= best) continue;
            nearest = i;
            best = delta.sqrMagnitude;
        }
        return nearest;
    }

    void Drop(int slot)
    {
        if (slot == _drag && _drag >= 0)
        {
            _placed[_drag] = true;
            _currentValue++;
        }
        CancelDrag();
        if (_currentValue == Count) WinGame();
    }

    void CancelDrag()
    {
        if (_drag < 0) return;
        ReturnPiece(_drag);
        _drag = -1;
        foreach (var slot in _slots) slot.color = _empty;
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused) CancelDrag();
    }

    public override void WinGame() => Finish(true);
    public override void LossGame() => Finish(false);

    void Finish(bool won)
    {
        if (_condition != EGameCondition.Playing) return;
        CancelDrag();
        _condition = won ? EGameCondition.Win : EGameCondition.Loss;
        if (won)
        {
            foreach (var piece in _pieces) piece.enabled = false;
            foreach (var slot in _slots) slot.enabled = false;
            _result.enabled = true;
        }
        NotifyGameEnd(won);
    }
}

