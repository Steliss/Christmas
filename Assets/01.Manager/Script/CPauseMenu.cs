using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-1000)]
[DisallowMultipleComponent]
public sealed class CPauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private Button _quitButton;
    [SerializeField] private string _mainMenuScene = "Assets/00.Scenes/00.Title.unity";

    public static bool IsPaused { get; private set; }

    private CKeyboardManager _keyboardManager;
    private CMouseManager _mouseManager;
    private bool _restoreKeyboard;
    private bool _restoreMouse;
    private bool _ownsPause;
    private float _previousTimeScale;
    private bool _previousAudioPause;
    private bool _previousCursorVisible;
    private CursorLockMode _previousCursorLock;
    private GameObject _previousSelection;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPauseState()
    {
        IsPaused = false;
        SceneManager.sceneLoaded -= CreateForScene;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneLoad()
    {
        SceneManager.sceneLoaded += CreateForScene;
    }

    private static void CreateForScene(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single ||
            (scene.name != "GameScene" && scene.name != "01.TreeLobby" && scene.name != "StoryScene"))
        {
            return;
        }

        if (FindFirstObjectByType<CPauseMenu>() != null)
            return;

        GameObject prefab = Resources.Load<GameObject>("PauseMenu");
        if (prefab != null)
            Instantiate(prefab);
        else
            Debug.LogError("[CPauseMenu] Resources/PauseMenu prefab을 찾을 수 없습니다.");
    }

    private void Awake()
    {
        if (_panel == null || _resumeButton == null || _mainMenuButton == null || _quitButton == null)
        {
            Debug.LogError("[CPauseMenu] 메뉴 UI 연결을 확인해주세요.", this);
            enabled = false;
            return;
        }

        _panel.SetActive(false);
        _resumeButton.onClick.AddListener(ResumeGame);
        _mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        _quitButton.onClick.AddListener(QuitGame);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
            return;

        if (_ownsPause)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        // The existing result transition also pauses time. Let it finish first.
        if (_ownsPause || IsPaused || Time.timeScale <= 0f || _panel == null)
            return;

        _keyboardManager = FindFirstObjectByType<CKeyboardManager>();
        _mouseManager = FindFirstObjectByType<CMouseManager>();
        _restoreKeyboard = _keyboardManager != null && _keyboardManager.enabled;
        _restoreMouse = _mouseManager != null && _mouseManager.enabled;
        _previousTimeScale = Time.timeScale;
        _previousAudioPause = AudioListener.pause;
        _previousCursorVisible = Cursor.visible;
        _previousCursorLock = Cursor.lockState;

        _ownsPause = true;
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (_restoreKeyboard)
            _keyboardManager.enabled = false;
        if (_restoreMouse)
            _mouseManager.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        _panel.SetActive(true);

        if (EventSystem.current != null)
        {
            _previousSelection = EventSystem.current.currentSelectedGameObject;
            EventSystem.current.SetSelectedGameObject(_resumeButton.gameObject);
        }
    }

    public void ResumeGame()
    {
        if (!_ownsPause)
            return;

        _ownsPause = false;
        IsPaused = false;
        _panel.SetActive(false);
        Time.timeScale = _previousTimeScale;
        AudioListener.pause = _previousAudioPause;
        Cursor.lockState = _previousCursorLock;
        Cursor.visible = _previousCursorVisible;

        if (_restoreKeyboard && _keyboardManager != null)
            _keyboardManager.enabled = true;
        if (_restoreMouse && _mouseManager != null)
            _mouseManager.enabled = true;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(_previousSelection != null && _previousSelection.activeInHierarchy
                ? _previousSelection
                : null);

        _previousSelection = null;
    }

    public void ReturnToMainMenu()
    {
        if (!_ownsPause)
            return;

        int buildIndex = SceneUtility.GetBuildIndexByScenePath(_mainMenuScene);
        if (buildIndex < 0)
        {
            Debug.LogError("[CPauseMenu] 메인 메뉴 씬을 Build Settings에서 확인해주세요.", this);
            return;
        }

        ResumeGame();
        SceneManager.LoadScene(buildIndex);
    }

    public void QuitGame()
    {
        ResumeGame();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDisable()
    {
        ResumeGame();
    }
}
