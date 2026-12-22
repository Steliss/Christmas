using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[DisallowMultipleComponent]
public sealed class BoardWorldView : BaseMeshEffect
{
    [SerializeField] Camera gameCamera;
    [SerializeField] RectTransform playArea;

    [Tooltip("Keep the playable opening inside the felt stitching on the Christmas board.")]
    [SerializeField] bool useFeltBounds = true;
    [SerializeField, Range(0f, 0.15f)] float sideInset = 0.03333333f;
    [SerializeField, Range(0f, 0.25f)] float topInset = 0.08438819f;
    [SerializeField, Range(0f, 0.35f)] float bottomInset = 0.19620253f;

    [Header("Game framing")]
    [SerializeField] CGameFlowManager flow;
    [SerializeField, Range(1f, 2f)] float balanceZoom = 1.50f;
    [SerializeField] Vector2 balanceCenter = new Vector2(0f, -1.25f);
    [SerializeField, Range(1f, 2f)] float carpetZoom = 1.52f;
    [SerializeField] Vector2 carpetCenter = new Vector2(0.78f, 0.32f);
    enum ViewMode { Standard, Balance, Carpet }
    ViewMode mode;

    void OnGameStarted(MiniGameSO game)
    {
        mode = ViewMode.Standard;
        if (!game) return;
        if (game.MiniGameID == "MiniGame0505" || game.MiniGameName == "BalanceGame")
            mode = ViewMode.Balance;
        else if (game.MiniGameID == "MiniGame0504" || game.MiniGameName == "CleaningRug")
            mode = ViewMode.Carpet;
    }

    void ResetView(StageSO stage) => mode = ViewMode.Standard;

    public void SetRugView(bool active)
    {
        if (active) mode = ViewMode.Carpet;
        else if (mode == ViewMode.Carpet) mode = ViewMode.Standard;
    }

    Image panel;
    SpriteRenderer backing;
    float initialSize;
    Vector3 initialPosition;
    bool originalRaycast;
    bool running;
    Rect opening;
    readonly Vector3[] corners = new Vector3[4];
    readonly UIVertex[] quad = new UIVertex[4];

    protected override void OnEnable()
    {
        base.OnEnable();
        if (!Application.isPlaying) return;
        panel = GetComponent<Image>();
        if (!gameCamera) gameCamera = Camera.main;
        if (!playArea) playArea = transform.Find("PlayArea") as RectTransform;
        if (!gameCamera || !gameCamera.orthographic || (!useFeltBounds && !playArea) || !panel.overrideSprite ||
            !panel.canvas || panel.canvas.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay ||
            panel.type != Image.Type.Simple || panel.preserveAspect || panel.useSpriteMesh)
        {
            Debug.LogError("BoardWorldView: Main Camera (Orthographic), PlayArea, Overlay Canvas, Simple Image 설정을 확인하세요. Preserve Aspect와 Use Sprite Mesh는 꺼주세요.", this);
            return;
        }
        mode = ViewMode.Standard;
        if (!flow) flow = FindFirstObjectByType<CGameFlowManager>();
        if (flow)
        {
            flow.OnMiniGameStarted += OnGameStarted;
            flow.OnStageEnded += ResetView;
        }
        else Debug.LogWarning("BoardWorldView: GameFlowManager를 연결하면 게임별 배율이 적용됩니다.", this);
        initialSize = gameCamera.orthographicSize;
        initialPosition = gameCamera.transform.position;
        originalRaycast = panel.raycastTarget;
        panel.raycastTarget = false;
        var obj = new GameObject("Board Backing (Runtime)", typeof(SpriteRenderer));
        backing = obj.GetComponent<SpriteRenderer>();
        backing.sprite = panel.overrideSprite;
        backing.sortingLayerName = "Default";
        backing.sortingOrder = -30000;
        opening = default;
        running = true;
        Canvas.ForceUpdateCanvases();
        LateUpdate();
    }

    protected override void OnDisable()
    {
        if (running)
        {
            running = false;
            if (flow)
            {
                flow.OnMiniGameStarted -= OnGameStarted;
                flow.OnStageEnded -= ResetView;
            }
            if (gameCamera)
            {
                gameCamera.orthographicSize = initialSize;
                gameCamera.transform.position = initialPosition;
            }
            if (panel) panel.raycastTarget = originalRaycast;
            if (backing) Destroy(backing.gameObject);
        }
        base.OnDisable();
    }

    protected override void Start()
    {
        base.Start();
        if (!running) return;
        LateUpdate();
        panel.SetVerticesDirty();
    }

    void LateUpdate()
    {
        if (!running || !gameCamera || !backing || !panel) return;
        RectTransform board = panel.rectTransform;
        Rect rect = board.rect;
        Rect next;
        if (useFeltBounds || !playArea)
        {
            next = Rect.MinMaxRect(rect.xMin + rect.width * sideInset,
                                   rect.yMin + rect.height * bottomInset,
                                   rect.xMax - rect.width * sideInset,
                                   rect.yMax - rect.height * topInset);
        }
        else
        {
            playArea.GetWorldCorners(corners);
            Vector3 lo = board.InverseTransformPoint(corners[0]);
            Vector3 hi = board.InverseTransformPoint(corners[2]);
            next = Rect.MinMaxRect(Mathf.Max(rect.xMin, lo.x), Mathf.Max(rect.yMin, lo.y),
                                   Mathf.Min(rect.xMax, hi.x), Mathf.Min(rect.yMax, hi.y));
        }
        if (next.width <= 0 || next.height <= 0) return;
        if (opening != next)
        {
            opening = next;
            panel.SetVerticesDirty();
        }

        Rect view = gameCamera.pixelRect;
        Vector3 a = board.TransformPoint(next.min);
        Vector3 b = board.TransformPoint(next.max);
        if (view.width < 1 || view.height < 1 || b.y <= a.y || b.x <= a.x) return;
        float zoom = Mathf.Max(view.width / (b.x - a.x), view.height / (b.y - a.y));
        float factor = mode == ViewMode.Balance ? balanceZoom : mode == ViewMode.Carpet ? carpetZoom : 1f;
        Vector2 focus = mode == ViewMode.Balance ? balanceCenter : mode == ViewMode.Carpet ? carpetCenter : Vector2.zero;
        gameCamera.orthographicSize = initialSize * zoom / Mathf.Max(1f, factor);
        float units = 2f * gameCamera.orthographicSize / view.height;
        Transform cam = gameCamera.transform;
        Vector2 delta = view.center - (Vector2)((a + b) * 0.5f);
        cam.position = initialPosition + (cam.right * delta.x + cam.up * delta.y) * units;

        cam.position += cam.right * focus.x + cam.up * focus.y;
        board.GetWorldCorners(corners);
        Vector3 center = (corners[0] + corners[2]) * 0.5f;
        center.z = Mathf.Clamp(11f, gameCamera.nearClipPlane + 0.01f, gameCamera.farClipPlane - 0.01f);
        backing.transform.SetPositionAndRotation(gameCamera.ScreenToWorldPoint(center), cam.rotation);
        Vector3 span = corners[2] - corners[0];
        Vector3 size = backing.sprite.bounds.size;
        backing.transform.localScale = new Vector3(span.x * units / size.x, span.y * units / size.y, 1);
        backing.color = panel.color;
        backing.enabled = panel.enabled;
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!running || opening.width <= 0 || vh.currentVertCount != 4) return;
        UIVertex bl = default, tr = default;
        vh.PopulateUIVertex(ref bl, 0);
        vh.PopulateUIVertex(ref tr, 2);
        float l = bl.position.x, r = tr.position.x, b = bl.position.y, t = tr.position.y;
        if (r <= l || t <= b) return;
        vh.Clear();
        void Strip(float x0, float y0, float x1, float y1)
        {
            if (x1 <= x0 || y1 <= y0) return;
            for (int i = 0; i < 4; ++i)
            {
                float x = i < 2 ? x0 : x1;
                float y = i == 1 || i == 2 ? y1 : y0;
                quad[i] = bl;
                quad[i].position = new Vector3(x, y, bl.position.z);
                quad[i].uv0 = new Vector4(
                    Mathf.Lerp(bl.uv0.x, tr.uv0.x, (x - l) / (r - l)),
                    Mathf.Lerp(bl.uv0.y, tr.uv0.y, (y - b) / (t - b)), 0, 0);
            }
            vh.AddUIVertexQuad(quad);
        }
        Strip(l, b, r, opening.yMin);
        Strip(l, opening.yMax, r, t);
        Strip(l, opening.yMin, opening.xMin, opening.yMax);
        Strip(opening.xMax, opening.yMin, r, opening.yMax);
    }
}