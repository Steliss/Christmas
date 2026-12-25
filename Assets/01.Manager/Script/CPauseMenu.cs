using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DefaultExecutionOrder(-1000)]
[DisallowMultipleComponent]
public sealed class CPauseMenu : MonoBehaviour
{
    [SerializeField] private CGameFlowManager _flow;
    [SerializeField] private CKeyboardManager _keyboardManager;
    [SerializeField] private CMouseManager _mouseManager;
    [SerializeField] private GameObject _panel;
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _resumeButton;

    private static CPauseMenu _activeMenu;
    public static bool IsPaused => _activeMenu != null;

    private float _previousTimeScale;
    private bool _previousAudioPause;
    private bool _previousCursorVisible;
    private CursorLockMode _previousCursorLock;
    private bool _restoreKeyboard;
    private bool _restoreMouse;
    private EventSystem _eventSystem;
    private GameObject _previousSelection;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        _activeMenu = null;
    }

    private void Awake()
    {
        if (_flow == null || _keyboardManager == null || _mouseManager == null ||
            _panel == null || _pauseButton == null || _resumeButton == null)
        {
            Debug.LogError("[CPauseMenu] 일시정지 메뉴와 입력 연결을 확인하세요.", this);
            enabled = false;
            return;
        }

        _panel.SetActive(false);
    }

    private void OnEnable()
    {
        _pauseButton.onClick.AddListener(Pause);
        _resumeButton.onClick.AddListener(Resume);
    }

    private void OnDisable()
    {
        if (_pauseButton != null)
            _pauseButton.onClick.RemoveListener(Pause);
        if (_resumeButton != null)
            _resumeButton.onClick.RemoveListener(Resume);
        Resume();
    }

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame != true)
            return;

        if (_activeMenu == this)
            Resume();
        else
            Pause();
    }

    private void Pause()
    {
        // Result videos also own time scale while they are playing.
        if (IsPaused || !_flow.IsRoundPlaying || Time.timeScale <= 0f)
            return;

        _previousTimeScale = Time.timeScale;
        _previousAudioPause = AudioListener.pause;
        _previousCursorVisible = Cursor.visible;
        _previousCursorLock = Cursor.lockState;
        _restoreKeyboard = _keyboardManager.enabled;
        _restoreMouse = _mouseManager.enabled;
        _eventSystem = EventSystem.current;
        _previousSelection = _eventSystem != null ? _eventSystem.currentSelectedGameObject : null;

        _activeMenu = this;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (_restoreKeyboard)
            _keyboardManager.enabled = false;
        if (_restoreMouse)
        {
            _mouseManager.CancelCurrentInteraction();
            _mouseManager.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        _panel.SetActive(true);
        if (_eventSystem != null)
            _eventSystem.SetSelectedGameObject(_resumeButton.gameObject);
    }

    private void Resume()
    {
        if (_activeMenu != this)
            return;

        _activeMenu = null;
        if (_panel != null)
            _panel.SetActive(false);
        Time.timeScale = _previousTimeScale;
        AudioListener.pause = _previousAudioPause;
        Cursor.lockState = _previousCursorLock;
        Cursor.visible = _previousCursorVisible;

        if (_restoreKeyboard && _keyboardManager != null)
            _keyboardManager.enabled = true;
        if (_restoreMouse && _mouseManager != null)
            _mouseManager.enabled = true;
        if (_eventSystem != null && _eventSystem.isActiveAndEnabled)
            _eventSystem.SetSelectedGameObject(_previousSelection != null && _previousSelection.activeInHierarchy ? _previousSelection : null);

        _eventSystem = null;
        _previousSelection = null;
    }
}
