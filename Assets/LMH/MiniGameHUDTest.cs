using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

public class MiniGameHUDTest : MonoBehaviour
{
    [SerializeField] private MiniGameHUD hud;
    [SerializeField] private Button pauseButton;
    [SerializeField, Min(1)] private int targetWins = 5;
    [SerializeField, Min(1)] private int roundSeconds = 15;

    [Header("Pause Options")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Slider masterVolume;

    [Header("Door Transition (Full clips)")]
    [SerializeField] private VideoPlayer doorPlayer;
    [SerializeField] private VideoClip winClip;
    [SerializeField] private VideoClip lossClip;

    private RawImage doorImage;
    private bool transitioning;
    private bool guideUpdated;
    private bool playbackEnded;
    private float elapsed;
    private const int MaxLives = 3;
    private int lives;
    private int wins;
    private int round;
    private float remaining;
    private bool paused;
    private bool finished;

    private void OnEnable()
    {
        if (!hud || !hud.IsConfigured() || !pauseButton)
        {
            Debug.LogError("MiniGameHUD와 테스트 컴포넌트의 빈 칸을 확인하세요. Empty Heart도 연결하세요.", this);
            enabled = false;
            return;
        }

        if (doorPlayer)
        {
            doorImage = doorPlayer.GetComponent<RawImage>();
            doorPlayer.playOnAwake = false;
            doorPlayer.isLooping = false;
            doorPlayer.waitForFirstFrame = true;
            doorPlayer.sendFrameReadyEvents = true;
            doorPlayer.frameReady += OnVideoFrame;
            doorPlayer.loopPointReached += OnVideoEnd;
            doorPlayer.errorReceived += OnVideoError;
            if (doorImage && doorPlayer.targetTexture)
                doorImage.texture = doorPlayer.targetTexture;
        }

        pauseButton.onClick.AddListener(TogglePause);
        if (resumeButton)
            resumeButton.onClick.AddListener(Resume);

        if (masterVolume)
        {
            masterVolume.wholeNumbers = false;
            masterVolume.minValue = 0f;
            masterVolume.maxValue = 1f;
            masterVolume.SetValueWithoutNotify(AudioListener.volume);
            masterVolume.onValueChanged.AddListener(SetMasterVolume);
        }

        Restart();
    }

    private void OnDisable()
    {
        if (doorPlayer)
        {
            doorPlayer.frameReady -= OnVideoFrame;
            doorPlayer.loopPointReached -= OnVideoEnd;
            doorPlayer.errorReceived -= OnVideoError;
            doorPlayer.sendFrameReadyEvents = false;
        }
        ClearDoor();
        if (pauseButton)
        {
            pauseButton.onClick.RemoveListener(TogglePause);
            pauseButton.interactable = true;
        }
        if (resumeButton)
            resumeButton.onClick.RemoveListener(Resume);
        if (masterVolume)
            masterVolume.onValueChanged.RemoveListener(SetMasterVolume);
        if (pausePanel)
            pausePanel.SetActive(false);
    }

    private void Restart()
    {
        ClearDoor();
        lives = MaxLives;
        wins = 0;
        round = 0;
        paused = false;
        finished = false;
        pauseButton.interactable = true;
        if (pausePanel)
            pausePanel.SetActive(false);
        hud.SetChapter(1, "놀이");
        hud.SetLives(lives, MaxLives);
        hud.SetProgress(0f);
        StartRound();
    }

    private void StartRound()
    {
        remaining = roundSeconds;
        hud.SetTime(remaining);
        ShowGuide();
    }

    private void ShowGuide()
    {
        switch (round % 3)
        {
            case 0: hud.SetGuide("장난감을 잡아라!", "SPACE"); break;
            case 1: hud.SetGuide("랑이를 따라가라!", "WASD"); break;
            case 2: hud.SetGuide("공을 굴려라!", "드래그"); break;
        }
    }

    private void SetMasterVolume(float volume)
    {
        AudioListener.volume = Mathf.Clamp01(volume);
    }

    private void Resume()
    {
        if (paused)
            TogglePause();
    }

    private void TogglePause()
    {
        if (finished)
            return;

        paused = !paused;
        if (pausePanel)
            pausePanel.SetActive(paused);
        if (transitioning)
        {
            if (doorPlayer && !playbackEnded)
            {
                if (paused) doorPlayer.Pause();
                else doorPlayer.Play();
            }
            return;
        }
        if (paused)
            hud.SetGuide("일시정지", "ESC");
        else
            ShowGuide();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            Restart();
            return;
        }

        if (finished)
            return;

        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
            return;
        }

        if (paused)
            return;

        if (transitioning)
        {
            elapsed += Time.unscaledDeltaTime;
            if (playbackEnded || !doorPlayer || !doorPlayer.isActiveAndEnabled || elapsed > 8f)
            {
                if (!playbackEnded)
                    Debug.LogWarning("문 영상 재생 지연으로 다음 단계로 넘어갑니다.", this);
                CompleteTransition();
            }
            return;
        }

        if (keyboard != null && keyboard.jKey.wasPressedThisFrame)
        {
            FinishRound(true);
            return;
        }

        if (keyboard != null && keyboard.kKey.wasPressedThisFrame)
        {
            FinishRound(false);
            return;
        }

        int previousTime = Mathf.CeilToInt(remaining);
        remaining = Mathf.Max(0f, remaining - Time.deltaTime);
        if (Mathf.CeilToInt(remaining) != previousTime)
            hud.SetTime(remaining);

        if (remaining <= 0f)
            FinishRound(false);
    }

    private void FinishRound(bool success)
    {
        if (success)
            wins++;
        else
            lives--;

        hud.SetLives(lives, MaxLives);
        hud.SetProgress((float)wins / Mathf.Max(1, targetWins));

        transitioning = true;
        guideUpdated = false;
        playbackEnded = false;
        elapsed = 0f;
        VideoClip clip = success ? winClip : lossClip;
        if (!clip || !doorPlayer || !doorPlayer.isActiveAndEnabled ||
            !doorImage || !doorPlayer.targetTexture)
        {
            Debug.LogWarning("DoorAnimation의 Video Player, Raw Image, Target Texture와 Full 영상 연결을 확인하세요.", this);
            CompleteTransition();
            return;
        }

        doorImage.enabled = false;
        doorPlayer.clip = clip;
        doorPlayer.Play();
    }

    private void OnVideoFrame(VideoPlayer source, long frame)
    {
        if (!transitioning || playbackEnded) return;
        if (paused)
        {
            source.Pause();
            return;
        }
        if (doorImage) doorImage.enabled = true;

        if (frame >= 24 && !guideUpdated && wins < targetWins && lives > 0)
        {
            guideUpdated = true;
            round++;
            ShowGuide();
        }
    }

    private void OnVideoEnd(VideoPlayer source)
    {
        if (transitioning) playbackEnded = true;
    }

    private void OnVideoError(VideoPlayer source, string message)
    {
        if (!transitioning) return;
        Debug.LogWarning("미닫이문 영상 오류: " + message, this);
        playbackEnded = true;
    }

    private void ClearDoor()
    {
        transitioning = false;
        if (doorImage) doorImage.enabled = false;
        if (doorPlayer && doorPlayer.isActiveAndEnabled) doorPlayer.Stop();
    }

    private void CompleteTransition()
    {
        ClearDoor();
        if (lives == 0 || wins >= targetWins)
        {
            finished = true;
            pauseButton.interactable = false;
            hud.SetTime(0f);
            hud.SetGuide(lives == 0 ? "게임 오버" : "챕터 성공!", "R");
            return;
        }

        if (!guideUpdated) round++;
        StartRound();
    }
}