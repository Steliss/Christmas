using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent, RequireComponent(typeof(AudioManager))]
public sealed class ChapterBgmManager : MonoBehaviour
{
    private enum Transition { 즉시, 페이드, 크로스페이드 }
    [SerializeField] private AudioSource musicReference;
    [SerializeField] private AudioSource effectsReference;
    [SerializeField] private AudioClip[] chapters = new AudioClip[10];
    [SerializeField] private Transition transition = Transition.즉시;
    [Min(0)] [SerializeField] private float seconds = 0.5f;

    public static ChapterBgmManager Active { get; private set; }
    private AudioManager manager;
    private CGameFlowManager flow;
    private MiniGameSO round;
    private int wins, total;
    private bool running, muted, restore;
    private Track chapter, special, selected;
    private float duration;

    private sealed class Track
    {
        public readonly AudioSource source;
        private bool playing, started;
        private float gain;
        public float Gain => gain;
        public Track(AudioSource source) { this.source = source; }
        public void Load(AudioClip clip)
        {
            if (source.clip == clip) return;
            Clear();
            source.clip = clip;
        }
        public void Clear()
        {
            source.Stop();
            source.clip = null;
            playing = started = false;
            gain = 0;
        }
        public void Tick(bool audible, bool pause, float step, AudioSource reference)
        {
            if (!source.clip) return;
            if (!pause) gain = Mathf.MoveTowards(gain, audible ? 1f : 0f, step);
            source.volume = reference.volume * gain;
            source.mute = reference.mute;
            bool want = !pause && (gain > 0 || audible);
            if (want == playing) return;
            playing = want;
            if (!want) source.Pause();
            else
            {
                if (started) source.UnPause();
                else { source.Play(); started = true; }
            }
        }
    }

#if UNITY_EDITOR
    private void Reset()
    {
        var serialized = new UnityEditor.SerializedObject(GetComponent<AudioManager>());
        musicReference = serialized.FindProperty("bgmSource")?.objectReferenceValue as AudioSource;
        effectsReference = serialized.FindProperty("seSource")?.objectReferenceValue as AudioSource;
    }
#endif

    private void OnEnable()
    {
        manager = GetComponent<AudioManager>();
        if (!musicReference || !effectsReference || musicReference == effectsReference)
        {
            Debug.LogError("ChapterBgmManager의 BGM과 SE에 AudioManager와 같은 두 소스를 연결하세요.", this);
            enabled = false;
            return;
        }
        if (chapter == null)
        {
            chapter = new Track(NewSource(transform, "Chapter BGM", musicReference));
            special = new Track(NewSource(transform, "Mini Game BGM", musicReference));
        }
        SceneManager.sceneLoaded += Loaded;
        Bind();
    }

    private static AudioSource NewSource(Transform parent, string label, AudioSource reference)
    {
        var obj = new GameObject(label);
        obj.transform.SetParent(parent, false);
        var source = obj.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0;
        source.outputAudioMixerGroup = reference.outputAudioMixerGroup;
        return source;
    }

    internal AudioSource NewLoop(Transform parent) => NewSource(parent, "Mouse SE", effectsReference);
    internal void SyncLoop(AudioSource source)
    {
        source.volume = effectsReference.volume;
        source.mute = effectsReference.mute;
    }

    private void Loaded(Scene scene, LoadSceneMode mode) => Bind();
    private void Bind()
    {
        var next = FindFirstObjectByType<CGameFlowManager>();
        if (flow && flow == next) return;
        Unbind();
        flow = next;
        if (!flow) return;
        flow.OnStageStarted += Begin;
        flow.OnStageEnded += End;
        flow.OnGameOver += StopStage;
        flow.OnLifeChanged += Life;
        flow.OnMiniGameStarted += StartRound;
        flow.OnMiniGameEnded += EndRound;
    }

    private void Unbind()
    {
        if (flow)
        {
            flow.OnStageStarted -= Begin;
            flow.OnStageEnded -= End;
            flow.OnGameOver -= StopStage;
            flow.OnLifeChanged -= Life;
            flow.OnMiniGameStarted -= StartRound;
            flow.OnMiniGameEnded -= EndRound;
        }
        flow = null;
        StopStage();
    }

    private void Begin(StageSO stage)
    {
        if (!stage || AudioManager.Instance != manager) return;
        StopStage();
        Active = this;
        running = true;
        wins = 0;
        total = stage.GetMiniGameCount();
        int index = stage.StageID - 1;
        manager.StopBgm();
        chapter.Load(index >= 0 && index < chapters.Length ? chapters[index] : null);
        Select(chapter);
    }

    private void StartRound(MiniGameSO data)
    {
        if (!running || !data) return;
        round = data;
        var sound = data.Prefab ? data.Prefab.GetComponent<MiniGameSound>() : null;
        if (!sound || !sound.enabled) { Select(chapter); return; }
        if (sound.Silence) { Select(null); return; }
        var clip = sound.Music;
        if (!clip || clip == chapter.source.clip) { Select(chapter); return; }
        special.Load(clip);
        Select(special);
    }

    private void EndRound(MiniGameSO data, bool success)
    {
        if (!running || !round || data != round) return;
        round = null;
        if (success) wins++;
        if (success && total > 0 && wins >= total) { StopStage(); return; }
        if (success) Select(chapter);
        else restore = true;
    }

    private void Life(int remaining, int max) { if (remaining <= 0) StopStage(); }
    private void End(StageSO stage) => StopStage();

    public void MuteStage() { muted = true; }
    public void UnmuteStage() { muted = false; }

    private void Select(Track next)
    {
        restore = false;
        selected = next;
        duration = transition == Transition.즉시 ? 0 : seconds;
        Mix(0);
    }

    private void Mix(float delta)
    {
        bool paused = Time.timeScale <= 0f;
        Track target = muted ? null : selected;
        float step = duration > 0 ? delta / duration : 1f;
        bool sequential = transition == Transition.페이드 && duration > 0;
        bool delayChapter = sequential && special.Gain > 0;
        bool delaySpecial = sequential && chapter.Gain > 0;
        chapter.Tick(target == chapter && !delayChapter, paused, step, musicReference);
        special.Tick(target == special && !delaySpecial, paused, step, musicReference);
        if (selected != special && special.Gain == 0 && special.source.clip) special.Clear();
    }

    private void LateUpdate()
    {
        if (!running) return;
        if (!flow) { StopStage(); return; }
        if (restore) Select(chapter);
        Mix(Time.unscaledDeltaTime);
    }

    private void StopStage()
    {
        if (Active == this) Active = null;
        running = restore = muted = false;
        selected = null;
        round = null;
        chapter?.Clear();
        special?.Clear();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= Loaded;
        Unbind();
    }
}

