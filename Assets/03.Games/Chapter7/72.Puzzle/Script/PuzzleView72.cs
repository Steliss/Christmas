using UnityEngine;
using UnityEngine.UI;
using static PuzzleBoard72;

internal sealed class PuzzleView72
{
    readonly Camera _camera;
    readonly RectTransform _canvas;
    readonly RawImage[] _slots = new RawImage[Count];
    readonly RawImage[] _images = new RawImage[Count];
    readonly CPuzzlePiece72[] _pieces = new CPuzzlePiece72[Count];
    readonly RawImage _result;
    readonly Color _empty = new Color32(218, 228, 224, 255);
    Vector2 _cell;
    float _gap;

    public PuzzleView72(Transform parent, Camera camera, IPuzzleDropTarget72 target)
    {
        _camera = camera;
        var canvas = new GameObject("Puzzle Canvas", typeof(Canvas)).GetComponent<Canvas>();
        canvas.transform.SetParent(parent, false);
        // CMouseManager의 물리 판정과 화면이 같은 월드 좌표계를 사용한다.
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = camera;
        canvas.sortingOrder = 5;
        _canvas = (RectTransform)canvas.transform;
        Background("Background", 0, new Color32(255, 246, 226, 255));
        Background("Board", .5f, new Color32(79, 113, 109, 255));
        for (int i = 0; i < Count; i++) _slots[i] = Panel($"Slot {i}");
        for (int i = 0; i < Count; i++)
        {
            var image = _images[i] = Panel($"Piece {i}");
            image.uvRect = new Rect((i % Columns) / (float)Columns,
                (Rows - 1 - i / Columns) / (float)Rows, 1f / Columns, 1f / Rows);
            _pieces[i] = image.gameObject.AddComponent<CPuzzlePiece72>();
            _pieces[i].Bind(i, target);
        }
        _result = Panel("Completed picture");
    }

    RawImage Panel(string label)
    {
        var panel = new GameObject(label, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        panel.transform.SetParent(_canvas, false);
        panel.raycastTarget = false;
        return panel;
    }

    void Background(string label, float start, Color color)
    {
        var image = Panel(label);
        image.color = color;
        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(start, 0);
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
    }

    public void SetPicture(Texture2D picture)
    {
        _result.texture = picture;
        _result.enabled = false;
        for (int i = 0; i < Count; i++)
        {
            _images[i].texture = picture;
            _images[i].enabled = _slots[i].enabled = true;
        }
    }

    Vector2 ViewSize => new Vector2(_camera.aspect, 1) * (2 * _camera.orthographicSize);
    public bool NeedsLayout => _canvas.sizeDelta != ViewSize;

    public void Layout(PuzzleBoard72 board, bool playing)
    {
        Vector2 size = ViewSize;
        _canvas.position = (Vector2)_camera.transform.position;
        _canvas.sizeDelta = size;
        float aspect = (float)_result.texture.width / _result.texture.height;
        float width = Mathf.Min(size.x * .445f, size.y * .78f * aspect);
        _cell = new Vector2(width / Columns, width / aspect / Rows);
        _gap = width * .016f;
        _result.rectTransform.sizeDelta = new Vector2(width, width / aspect) * 1.22f;
        Highlight(-1);
        for (int i = 0; i < Count; i++)
        {
            _slots[i].rectTransform.sizeDelta = _cell - Vector2.one * (_gap * .35f);
            _slots[i].rectTransform.anchoredPosition = Position(i, true);
            Arrange(i, board, playing);
        }
    }

    Vector2 Position(int index, bool right)
    {
        var step = right ? _cell : _cell + Vector2.one * _gap;
        float center = _canvas.sizeDelta.x * .25f;
        return new Vector2((right ? center : -center) + (index % Columns - 1) * step.x,
            (.5f - index / Columns) * step.y);
    }

    public void Arrange(int i, PuzzleBoard72 board, bool playing)
    {
        bool placed = board.IsPlaced(i);
        var position = placed ? Position(i, true) : Position(board.Home(i), false);
        _pieces[i].Arrange(position, _cell, playing && !placed);
    }

    public int NearestSlot(Vector2 center, PuzzleBoard72 board, float margin)
    {
        int nearest = -1;
        float best = float.PositiveInfinity;
        for (int i = 0; i < Count; i++)
        {
            if (board.IsPlaced(i)) continue;
            Vector2 delta = center - Position(i, true);
            if (Mathf.Abs(delta.x) > _cell.x * (.5f + margin) ||
                Mathf.Abs(delta.y) > _cell.y * (.5f + margin)) continue;
            if (delta.sqrMagnitude >= best) continue;
            nearest = i;
            best = delta.sqrMagnitude;
        }
        return nearest;
    }

    public void Highlight(int slot)
    {
        for (int i = 0; i < Count; i++)
            _slots[i].color = i == slot ? new Color32(255, 213, 115, 255) : _empty;
    }

    public void ShowCompleted()
    {
        foreach (var image in _images) image.enabled = false;
        foreach (var slot in _slots) slot.enabled = false;
        _result.enabled = true;
    }
}
