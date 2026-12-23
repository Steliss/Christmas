using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class ChapterStoryLink : MonoBehaviour
{
    [SerializeField] CGameFlowManager flow;
    [SerializeField] string storyScene = "StoryScene";
    [SerializeField] AudioClip victorySE;
    [SerializeField, Range(0.1f, 5f)] float victorySeconds = 1.35f;
    [SerializeField, Min(1)] int previewChapter = 1;
    bool loading;
    static CSaveData session;
    static int slot;
    static int pending;
    static int preview;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSession()
    {
        session = null;
        slot = pending = preview = 0;
    }

    public static CSaveData Session => session;

    void OnEnable()
    {
        if (!flow) flow = FindFirstObjectByType<CGameFlowManager>();
        if (flow) flow.OnStageEnded += ClearStage;
        else Debug.LogError("ChapterStoryLink에 GameFlowManager를 연결하세요.", this);
    }

    void OnDisable()
    {
        if (flow) flow.OnStageEnded -= ClearStage;
    }

    void ClearStage(StageSO stage)
    {
        if (stage && !loading && !CFreeModeSession.IsActive) StartCoroutine(Go(stage.StageID, false));
    }

    [ContextMenu("Preview Story (Play Mode Only)")]
    void Preview()
    {
        if (Application.isPlaying && isActiveAndEnabled && !loading)
            StartCoroutine(Go(previewChapter, true));
    }

    IEnumerator Go(int chapter, bool test)
    {
        if (chapter < 1 || !Application.CanStreamedLevelBeLoaded(storyScene))
        {
            Debug.LogError("장 번호와 Build Settings의 StoryScene을 확인하세요.", this);
            yield break;
        }
        loading = true;
        preview = test ? chapter : 0;
        if (!test)
        {
            var data = FindFirstObjectByType<DataManager>();
            if (data && data.CurrentSaveData != null && data.CurrentSlot >= 1 && data.CurrentSlot <= 3)
            {
                session = data.CurrentSaveData;
                slot = data.CurrentSlot;
            }
            else
            {
                if (session == null || slot != 0) session = new CSaveData();
                slot = 0;
                Debug.Log("활성 저장 슬롯 없음. 이번 플레이 중에만 진행을 유지합니다.");
            }
            pending = chapter;
            session.AddClearedStage(chapter);
            session.SetPendingStoryStage(chapter);
            Save();
        }
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager) audioManager.StopBgm();
        AudioClip sound = victorySE ? victorySE : MakeChime();
        if (audioManager) audioManager.PlaySe(sound);
        else
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.PlayOneShot(sound);
        }
        yield return new WaitForSecondsRealtime(victorySE ? victorySeconds : 1.35f);
        SceneManager.LoadScene(storyScene);
    }

    static AudioClip MakeChime()
    {
        const int rate = 44100;
        float[] samples = new float[(int)(1.3f * rate)];
        float[] notes = { 523.25f, 659.26f, 784f, 1046.5f };
        for (int k = 0; k < notes.Length; k++)
        {
            int start = (int)(k * .126f * rate);
            for (int j = start; j < samples.Length; j++)
            {
                float t = (j - start) / (float)rate;
                float phase = 2f * Mathf.PI * notes[k] * t;
                float env = Mathf.Min(1f, t * 220f) * Mathf.Exp(-5f * t)
                    * Mathf.Min(1f, (samples.Length - j) / 1800f);
                samples[j] += .23f * env * (Mathf.Sin(phase) + .25f * Mathf.Sin(phase * 2.01f));
            }
        }
        AudioClip sound = AudioClip.Create("Chapter Bells", samples.Length, 1, rate, false);
        sound.SetData(samples, 0);
        Object.Destroy(sound, 3f);
        return sound;
    }

    static void Save()
    {
        if (slot > 0 && !CSaveManager.SaveGame(session, slot))
            Debug.LogError("진행 저장 실패. 현재 플레이의 메모리에만 반영됐습니다.");
    }

    public static int EnterStory(int fallback, out bool earned)
    {
        earned = false;
        if (preview > 0)
        {
            int id = preview;
            preview = 0;
            return id;
        }
        if (pending > 0 && session != null && session.PendingStoryStageID == pending)
        {
            earned = true;
            return pending;
        }
        return fallback;
    }

    public static void Finish(int chapter, string ornament)
    {
        if (pending != chapter || session == null || session.PendingStoryStageID != chapter) return;
        if (string.IsNullOrWhiteSpace(ornament)) return;
        bool added = session.AcquireDecoration(ornament);
        session.ClearPendingStoryStage();
        pending = 0;
        Save();
        Debug.Log((added ? "장식 획득: " : "이미 보유한 장식: ") + ornament);
    }
}
