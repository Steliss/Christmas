using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Attach once to the scene instance of MiniGameCanvas.
[DefaultExecutionOrder(-150)]
[DisallowMultipleComponent]
public sealed class MiniGamePause : MonoBehaviour
{
    [SerializeField] CGameFlowManager flow;
    [SerializeField] Button pauseButton, resumeButton;
    [SerializeField] GameObject pausePanel;

    CKeyboardManager keys;
    CMouseManager mouse;
    static MiniGamePause activePause;
    public static bool IsPaused => activePause != null;

    bool playing, restoreKeys, restoreMouse, previousAudioPause;
    float speed;
    EventTrigger trigger;
    EventTrigger.Entry press;
    bool wired;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetPause() => activePause = null;

    void OnEnable()
    {
        if (!flow) flow = FindFirstObjectByType<CGameFlowManager>();
        if (!pauseButton) pauseButton = transform.Find("HUDPanel/Topbar/PauseButton")?.GetComponent<Button>();
        if (!pausePanel) pausePanel = transform.Find("PausePanel")?.gameObject;
        if (!resumeButton && pausePanel)
            resumeButton = pausePanel.transform.Find("OptionsCard/ResumeButton")?.GetComponent<Button>();
        if (!flow || !pauseButton || !resumeButton || !pausePanel || pausePanel == gameObject)
        {
            Debug.LogError("MiniGamePause 연결 확인: Flow, Pause Button, Pause Panel, Resume Button", this);
            enabled = false;
            return;
        }

        keys = FindFirstObjectByType<CKeyboardManager>();
        mouse = FindFirstObjectByType<CMouseManager>();
        pausePanel.SetActive(false);
        pauseButton.interactable = false;
        var overlay = pausePanel.GetComponent<Canvas>();
        if (!overlay) overlay = pausePanel.AddComponent<Canvas>();
        overlay.overrideSorting = true;
        overlay.sortingOrder = 30000;
        if (!pausePanel.GetComponent<GraphicRaycaster>()) pausePanel.AddComponent<GraphicRaycaster>();

        // Stop the gameplay mouse listener before its release/global click.
        trigger = pauseButton.GetComponent<EventTrigger>();
        if (!trigger) trigger = pauseButton.gameObject.AddComponent<EventTrigger>();
        press = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        press.callback.AddListener(OnPress);
        trigger.triggers.Add(press);
        pauseButton.onClick.AddListener(Open);
        resumeButton.onClick.AddListener(Resume);
        flow.OnMiniGameStarted += Begin;
        flow.OnMiniGameEnded += End;
        flow.OnStageEnded += Finish;
        wired = true;
    }

    void OnPress(BaseEventData data)
    {
        if (data is PointerEventData p && p.button == PointerEventData.InputButton.Left &&
            pauseButton.IsInteractable()) Open();
    }

    void Begin(MiniGameSO game)
    {
        Resume();
        playing = true;
    }

    void End(MiniGameSO game, bool win)
    {
        playing = false;
        Resume();
        pauseButton.interactable = false;
    }

    void Finish(StageSO stage) => End(null, true);

    void Update()
    {
        if (!playing) return;
        if (activePause == this && !pausePanel.activeInHierarchy) { Resume(); return; }
        pauseButton.interactable = !IsPaused && Time.timeScale > 0f;
        if (Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;
        if (activePause == this) Resume();
        else Open();
    }

    void Open()
    {
        if (!playing || IsPaused || Time.timeScale <= 0f) return;
        speed = Time.timeScale;
        activePause = this;
        previousAudioPause = AudioListener.pause;
        restoreKeys = keys && keys.enabled;
        restoreMouse = mouse && mouse.enabled;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (restoreMouse)
        {
            mouse.CancelCurrentInteraction();
            if (activePause != this) return;
            mouse.enabled = false;
        }
        if (restoreKeys) keys.enabled = false;
        pauseButton.interactable = false;
        pausePanel.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(null);
    }

    void Resume()
    {
        if (activePause != this) return;
        activePause = null;
        Time.timeScale = speed;
        AudioListener.pause = previousAudioPause;
        if (pausePanel) pausePanel.SetActive(false);
        if (restoreMouse && mouse) mouse.enabled = true;
        if (restoreKeys && keys) keys.enabled = true;
        EventSystem.current?.SetSelectedGameObject(null);
    }

    void OnDisable()
    {
        if (!wired) return;
        wired = false;
        playing = false;
        Resume();
        if (flow)
        {
            flow.OnMiniGameStarted -= Begin;
            flow.OnMiniGameEnded -= End;
            flow.OnStageEnded -= Finish;
        }
        if (trigger) trigger.triggers.Remove(press);
        if (pauseButton)
        {
            pauseButton.onClick.RemoveListener(Open);
            pauseButton.interactable = false;
        }
        if (resumeButton) resumeButton.onClick.RemoveListener(Resume);
    }
}

