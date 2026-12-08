using UnityEngine;

public class CCommandTest : MonoBehaviour
{
    [SerializeField] private CInputCommandHub _commandHub;
    [SerializeField] private string _downMessage;
    [SerializeField] private string _upMessage;


    private IInputCommand _wDownCommand;
    private IInputCommand _wUpCommand;

    private void Awake()
    {
        _wDownCommand = new CActionCommand(WDown);
        _wUpCommand = new CActionCommand(WUp);
    }

    private void OnEnable()
    {
        _commandHub.RegisterDown(EKeyAction.W, _wDownCommand);
        _commandHub.RegisterUp(EKeyAction.W, _wUpCommand);
    }

    private void OnDisable()
    {
        _commandHub.UnregisterDown(EKeyAction.W, _wDownCommand);
        _commandHub.UnregisterUp(EKeyAction.W, _wUpCommand);
    }

    private void WDown()
    {
        Debug.Log(_downMessage);
    }

    private void WUp()
    {
        Debug.Log(_upMessage);
    }
}