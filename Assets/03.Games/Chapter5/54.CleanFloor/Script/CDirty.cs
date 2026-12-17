
using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CDirty : MonoBehaviour
{
    #region 내부변수

    private Tilemap _tilemap;

    private BoundsInt _originBounds;
    private TileBase[] _originTiles;

    private int _totalTileCount;
    private int _remainingTileCount;

    #endregion

    #region 이벤트

    public event Action OnCleanCompleted;
    #endregion

    private void Awake()
    {
        _tilemap = GetComponent<Tilemap>();

        SaveTiles();
    }

    private void OnEnable()
    {
        ResetTiles();
    }


    private void SaveTiles()
    {
        _originBounds = _tilemap.cellBounds;
        _originTiles = _tilemap.GetTilesBlock(_originBounds);

        _totalTileCount = 0;

        foreach (TileBase tile in _originTiles)
        {
            if (tile != null)
            {
                _totalTileCount++;
            }
        }
    }

    private void ResetTiles()
    {
        _tilemap.ClearAllTiles();
        _tilemap.SetTilesBlock(_originBounds, _originTiles);

        _remainingTileCount = _totalTileCount;
    }


    

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (_remainingTileCount <= 0)
        {
            return;
        }


        Bounds bounds = other.bounds;

        Vector3Int min = _tilemap.WorldToCell(bounds.min);
        Vector3Int max = _tilemap.WorldToCell(bounds.max);

        for (int x = min.x; x <= max.x; x++)
        {
            for (int y = min.y; y <= max.y; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);

                if (_tilemap.HasTile(cellPos))
                {
                    _tilemap.SetTile(cellPos, null);
                    _remainingTileCount--;

                    if (_remainingTileCount == 0)
                    {
                        OnCleanCompleted?.Invoke();
                        return;
                    }
                }
            }
        }
    }
}
