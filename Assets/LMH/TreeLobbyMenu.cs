using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TreeLobbyMenu : MonoBehaviour
{
    Button next;
    CSaveData progress;
    TMP_Text label;
    int shown = -1;
    bool loading;
    static int requested;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetLaunch()
    {
        requested = 0;
        SceneManager.sceneLoaded -= Configure;
    }

    void Start()
    {
        progress = ChapterRoute.Current();
        next = transform.Find("NextChapterButton")?.GetComponent<Button>();
        if (next) label = next.GetComponentInChildren<TMP_Text>(true);
        Refresh();
    }

    void LateUpdate() => Refresh();

    void Refresh()
    {
        if (!next || loading) return;
        int chapter = ChapterRoute.Next(progress);
        if (chapter == shown) return;
        shown = chapter;
        next.interactable = chapter > 0;
        if (label) label.text = chapter < 0 ? "Place Ornament" :
            chapter == 0 ? "All Clear" : $"Chapter {chapter:00}";
    }

    public void StartNextChapter()
    {
        if (loading) return;
        int chapter = ChapterRoute.Next(progress);
        if (chapter <= 0) return;
        if (!Application.CanStreamedLevelBeLoaded("GameScene"))
        {
            Debug.LogError("Build Settings에서 GameScene을 확인하세요.", this);
            return;
        }
        loading = true;
        if (next) next.interactable = false;
        requested = chapter;
        SceneManager.sceneLoaded -= Configure;
        SceneManager.sceneLoaded += Configure;
        SceneManager.LoadScene("GameScene");
    }

    static void Configure(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "GameScene") return;
        int id = requested;
        ResetLaunch();
        if (id < 1 || id > 10) return;
        foreach (var root in scene.GetRootGameObjects())
        {
            var flow = root.GetComponentInChildren<CGameFlowManager>(true);
            if (!flow) continue;
            JsonUtility.FromJsonOverwrite("{\"_startStageID\":" + id + "}", flow);
            return;
        }
        Debug.LogError("GameScene에서 CGameFlowManager를 찾을 수 없습니다.");
    }
}

internal static class ChapterRoute
{
    public static string Ornament(int chapter) =>
        chapter == 1 ? "Ornament_01_paw" : $"Ornament_{chapter:00}";

    public static CSaveData Current()
    {
        var owner = Object.FindFirstObjectByType<DataManager>();
        return owner && owner.CurrentSaveData != null ? owner.CurrentSaveData : ChapterStoryLink.Session;
    }


    public static int Next(CSaveData data)
    {
        if (data == null) return 1;
        for (int id = 1; id <= 10; ++id)
        {
            var state = data.GetDecorationState(Ornament(id));
            if (state == EDecorationState.Acquired) return -1;
            if (state != EDecorationState.Equipped) return id;
        }
        return 0;
    }
}
