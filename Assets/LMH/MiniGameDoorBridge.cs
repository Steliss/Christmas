using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[DisallowMultipleComponent]
public sealed class MiniGameDoorBridge : MonoBehaviour
{
    [Header("GameScene")]
    [SerializeField] CGameFlowManager flow;
    [SerializeField] GameObject resultPanel;
    [SerializeField] Button nextButton;

    [Header("Full videos")]
    [SerializeField] VideoPlayer doorPlayer;
    [SerializeField] VideoClip winClip;
    [SerializeField] VideoClip lossClip;

    RawImage image;
    CanvasGroup group;
    CKeyboardManager keys;
    CMouseManager mouse;
    bool restoreKeys, restoreMouse;
    float oldAlpha, oldSpeed, started;
    bool oldInteractable, oldBlocks;
    bool active, sent, ended, failed, subscribed;
    int total, wins, lives = -1;
    bool defer;
    long lastFrame;

    void OnEnable()
    {
        if (!flow) flow = FindFirstObjectByType<CGameFlowManager>();
        if (!doorPlayer) doorPlayer = GetComponentInChildren<VideoPlayer>(true);
        if (doorPlayer) image = doorPlayer.GetComponent<RawImage>();
        if (!flow || !resultPanel || !nextButton ||
            !nextButton.transform.IsChildOf(resultPanel.transform) ||
            !doorPlayer || !image || !winClip || !lossClip || !doorPlayer.targetTexture)
        {
            Debug.LogError("MiniGameDoorBridge: Flow, ResultPanel, NextButton, DoorAnimation의 Video Player와 Raw Image, Target Texture, Full 영상 2개를 확인하세요.", this);
            return;
        }

        group = resultPanel.GetComponent<CanvasGroup>();
        if (!group) group = resultPanel.AddComponent<CanvasGroup>();
        keys = FindFirstObjectByType<CKeyboardManager>();
        mouse = FindFirstObjectByType<CMouseManager>();
        image.enabled = false;
        image.texture = doorPlayer.targetTexture;
        image.raycastTarget = false;
        doorPlayer.playOnAwake = false;
        doorPlayer.isLooping = false;
        doorPlayer.source = VideoSource.VideoClip;
        doorPlayer.renderMode = VideoRenderMode.RenderTexture;
        doorPlayer.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
        doorPlayer.waitForFirstFrame = true;
        doorPlayer.sendFrameReadyEvents = true;
        doorPlayer.frameReady += Frame;
        doorPlayer.loopPointReached += End;
        doorPlayer.errorReceived += Error;
        flow.OnStageStarted += Stage;
        flow.OnLifeChanged += Life;
        flow.OnMiniGameEnded += Result;
        subscribed = true;
    }

    void Stage(StageSO stage)
    {
        wins = 0;
        total = stage.GetMiniGameCount();
    }

    void Life(int current, int max) => lives = current;

    void Result(MiniGameSO game, bool success)
    {
        if (success) wins++;
        if (active || !group || !doorPlayer || !doorPlayer.isActiveAndEnabled || !image)
            return;

        defer = success ? total > 0 && wins >= total : lives == 1;
        active = true;
        sent = ended = failed = false;
        lastFrame = -1;
        started = Time.realtimeSinceStartup;
        oldAlpha = group.alpha;
        oldBlocks = group.blocksRaycasts;
        oldInteractable = group.interactable;
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
        oldSpeed = Time.timeScale;
        Time.timeScale = 0f;
        restoreKeys = keys && keys.enabled;
        restoreMouse = mouse && mouse.enabled;
        if (restoreKeys) keys.enabled = false;
        if (restoreMouse) mouse.enabled = false;

        image.enabled = false;
        doorPlayer.Stop();
        doorPlayer.clip = success ? winClip : lossClip;
        doorPlayer.Play();
    }

    void Frame(VideoPlayer source, long frame)
    {
        if (!active || failed) return;
        lastFrame = frame;
        if (image) image.enabled = true;
    }

    void End(VideoPlayer source) { if (active) ended = true; }
    void Error(VideoPlayer source, string reason)
    {
        if (!active) return;
        failed = true;
    }

    void LateUpdate()
    {
        if (!active) return;
        if (failed || !doorPlayer || !doorPlayer.isActiveAndEnabled || !image ||
            !nextButton || !resultPanel || Time.realtimeSinceStartup - started > 8f)
        {
            Restore();
            return;
        }

        if (!sent && !defer && lastFrame >= 26 && lastFrame <= 65 && !ended)
            Advance();

        if (active && ended)
        {
            bool pending = !sent;
            Restore();
            if (pending) Advance();
        }
    }

    void Advance()
    {
        if (sent || !nextButton || !nextButton.isActiveAndEnabled ||
            !resultPanel || !resultPanel.activeInHierarchy) return;
        sent = true;
        nextButton.onClick.Invoke();
    }

    void Restore()
    {
        if (!active) return;
        active = false;
        Time.timeScale = oldSpeed;
        if (image) image.enabled = false;
        if (doorPlayer) doorPlayer.Stop();
        if (group)
        {
            group.alpha = oldAlpha;
            group.blocksRaycasts = oldBlocks;
            group.interactable = oldInteractable;
        }
        if (restoreKeys && keys) keys.enabled = true;
        if (restoreMouse && mouse) mouse.enabled = true;
    }

    void OnDisable()
    {
        if (!subscribed) return;
        subscribed = false;
        if (flow)
        {
            flow.OnStageStarted -= Stage;
            flow.OnLifeChanged -= Life;
            flow.OnMiniGameEnded -= Result;
        }
        if (doorPlayer)
        {
            doorPlayer.frameReady -= Frame;
            doorPlayer.loopPointReached -= End;
            doorPlayer.errorReceived -= Error;
            doorPlayer.sendFrameReadyEvents = false;
        }
        Restore();
    }
}
