using UnityEngine;


public class CClickTest : MonoBehaviour, IMouseClick
{
    [SerializeField] private SpriteRenderer _renderer;


    public void OnClick(Vector2 worldPos)
    {
        _renderer.color = Random.ColorHSV();
    }
}