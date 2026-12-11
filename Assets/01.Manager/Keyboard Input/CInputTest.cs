using UnityEngine;

public class CInputTest : MonoBehaviour
{
    [SerializeField] private CKeyboardManager _inputManager;

    private void OnEnable()
    {
        _inputManager.OnKeyDown += KeyDown;
        _inputManager.OnKeyUp += KeyUp;
    }

    private void OnDisable()
    {
        _inputManager.OnKeyDown -= KeyDown;
        _inputManager.OnKeyUp -= KeyUp;
    }

    private void KeyDown(EKeyAction key)
    {
        Debug.Log($"누른 키 : {key}");
    }

    private void KeyUp(EKeyAction key)
    {
        Debug.Log($"뗀 키 : {key}");
    }
}