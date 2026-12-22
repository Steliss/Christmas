using UnityEngine;
using UnityEngine.Tilemaps;

public class CMouseMazeMap : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private GameObject StartOb;
    [SerializeField] private Tilemap _wallTilemap;
    [SerializeField] private TileBase _wallTile;
    [SerializeField] private Transform _goal;

    private const int WIDTH = CMouseMazeData.WIDTH;
    private const int HEIGHT = CMouseMazeData.HEIGHT;

    private static readonly BoundsInt _bounds = new BoundsInt(0, 1 - HEIGHT, 0, WIDTH, HEIGHT, 1);

    private readonly TileBase[] _tiles = new TileBase[WIDTH * HEIGHT];

    private TilemapCollider2D _wallCol;


    private void Awake()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
        }

        if (_camera == null)
        {
            Debug.LogError("카메라 확인.", this);
            enabled = false;
            return;
        }

        if (!_wallTilemap || !_wallTile || !_goal || !_wallTilemap.TryGetComponent(out _wallCol))
        {
            Debug.LogError("인스팩터 확인", this);
            enabled = false;
        }
    }

    // 맵생성
    public bool BuildMap(byte[] maze)
    {
        if (!isActiveAndEnabled || !StartOb || maze == null || maze.Length != WIDTH * HEIGHT)
        {
            Debug.LogError("미로 생성 불가", this);
            return false;
        }

        FitToCamera();

        for (int y = 0; y < HEIGHT; y++)
        {
            // 문자열과 배열이 반대임으로 순서를 바꿔주는 과정
            int row = (HEIGHT - 1 - y) * WIDTH;

            for (int x = 0; x < WIDTH; x++)
            {
                EMazeCell cell = CMouseMazeData.GetCell(maze, x, y);

                // 벽 이외의 셀은 null로 덮어 타일 제거
                _tiles[row + x] = cell == EMazeCell.Wall ? _wallTile : null;

                switch (cell)
                {
                    case EMazeCell.Start:
                        StartOb.transform.position = _wallTilemap.GetCellCenterWorld(new Vector3Int(x, -y, 0));
                        break;

                    case EMazeCell.Goal:
                        _goal.position = _wallTilemap.GetCellCenterWorld(new Vector3Int(x, -y, 0));
                        break;
                }
            }
        }

        // 타일 배치 
        _wallTilemap.SetTilesBlock(_bounds, _tiles);
        UpdateWallCollider();
        _goal.gameObject.SetActive(true);
        return true;
    }

    // 카메라 중심점에 미로를 15/9칸으로 배치
    private void FitToCamera()
    {
        float height = 2f * _camera.orthographicSize;
        float width = height * _camera.aspect;
        transform.localScale = new Vector3(width / WIDTH, height / HEIGHT, 1f);
        _wallTilemap.transform.localPosition = new Vector3(-WIDTH * 0.5f, HEIGHT * 0.5f - 1f, 0f);
    }

    // 콜라이더 확인후 갱신
    private void UpdateWallCollider()
    {
        if (_wallCol != null && _wallCol.isActiveAndEnabled)
        {
            _wallCol.ProcessTilemapChanges();
        }
    }

    public void ClearMap()
    {
        _wallTilemap.ClearAllTiles();

        UpdateWallCollider();
        _goal.gameObject.SetActive(false);
        StartOb.transform.position = Vector3.zero;
    }
}