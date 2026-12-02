using UnityEngine;

public class CGlobalClickTest : MonoBehaviour, IMouseGlobalClick
{
    [SerializeField] private CMouseManager _mouseManager;
    [SerializeField] private SpriteRenderer _renderer;

    private void OnEnable()
    {
        _mouseManager.GlobalClick += OnGlobalClick;
    }

    private void OnDisable()
    {
        _mouseManager.GlobalClick -= OnGlobalClick;
    }

    public void OnGlobalClick(Vector2 worldPos)
    {
        _renderer.color = Random.ColorHSV();
    }
}