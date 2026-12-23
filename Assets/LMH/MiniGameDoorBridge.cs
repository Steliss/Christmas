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
    [SerializeField] AudioClip chapterJingle;
    [SerializeField, Range(1, 10)] int previewChapter = 1;
    int chapter;
    WinterFinale finale;
    bool finalRound, previewing;
    [ContextMenu("Preview Chapter Clear (Play Mode)")]
    void PreviewClear()
    {
        if (!Application.isPlaying || !subscribed || active || !doorPlayer.isActiveAndEnabled) return;
        previewing = true;
        Result(null, true);
        if (!active) previewing = false;
    }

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
        if (finale) finale.ReleaseStoryCover();
        chapter = stage.StageID; WinterFinale.ResetFlag(); wins = 0;
        total = stage.GetMiniGameCount();
    }

    void Life(int current, int max) => lives = current;

    void Result(MiniGameSO game, bool success)
    {
        if (finale) finale.ReleaseStoryCover();
        if (success && !previewing) wins++;
        if (active || !group || !doorPlayer || !doorPlayer.isActiveAndEnabled || !image)
            return;

        defer = success ? total > 0 && wins >= total : lives == 1;
        finalRound = previewing || (success && defer && chapter >= 1 && chapter <= 10 && !CFreeModeSession.IsActive);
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
        if (finalRound)
        {
            if (!finale) finale = gameObject.AddComponent<WinterFinale>();
            finale.Begin(doorPlayer, previewing ? previewChapter : chapter, chapterJingle, previewing);
        }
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
        Debug.LogWarning("미닫이문 재생 오류: " + reason, this);
        failed = true;
    }

    void LateUpdate()
    {
        if (!active) return;
        if (finalRound && finale && doorPlayer && image && !failed)
        {
            float elapsed = Time.realtimeSinceStartup - started;
            if (lastFrame < 0 && elapsed < 1.5f) return;
            if (lastFrame < 0) image.enabled = true;
            finale.Tick(elapsed);
            if (elapsed >= 5f)
            {
                bool test = previewing;
                if (!test && chapterJingle && AudioManager.Instance) AudioManager.Instance.StopBgm();
                Restore();
                if (!test)
                {
                    finale.Finish(chapter, chapterJingle && AudioManager.Instance);
                    finale.HoldForStory();
                    Advance();
                    if (!sent && finale) finale.ReleaseStoryCover();
                }
            }
            return;
        }
        if (failed || !doorPlayer || !doorPlayer.isActiveAndEnabled || !image ||
            !nextButton || !resultPanel || Time.realtimeSinceStartup - started > 8f)
        {
            Debug.LogWarning("문 전환을 중단하고 기존 게임 진행 상태로 복귀합니다.", this);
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
        if (finalRound && finale) finale.Finish(chapter, false);
        finalRound = previewing = false;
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
        if (finale) finale.ReleaseStoryCover();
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
