using UnityEngine;
using UnityEngine.SceneManagement;

public static class CFreeModeSession
{
    public const int AllGamesStageID = 99;
    public const string MenuScenePath = "Assets/00.Scenes/FreeModeScene.unity";
    private const string GameScenePath = "Assets/00.Scenes/GameScene.unity";
    private const string TitleScenePath = "Assets/00.Scenes/00.Title.unity";

    public static int StageID { get; private set; }
    public static bool IsActive => StageID > 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession()
    {
        StageID = 0;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneLoad()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single && scene.name != "GameScene")
            StageID = 0;
    }

    public static bool PlayStage(int stageID)
    {
        if (stageID <= 0)
            return false;

        int buildIndex = SceneUtility.GetBuildIndexByScenePath(GameScenePath);
        if (buildIndex < 0)
        {
            Debug.LogError("[CFreeModeSession] GameScene이 Build Settings에 없습니다.");
            return false;
        }

        StageID = stageID;
        SceneManager.LoadScene(buildIndex);
        return true;
    }

    public static void OpenMenu()
    {
        OpenScene(MenuScenePath);
    }

    public static void OpenTitle()
    {
        OpenScene(TitleScenePath);
    }

    private static void OpenScene(string path)
    {
        int buildIndex = SceneUtility.GetBuildIndexByScenePath(path);
        if (buildIndex < 0)
        {
            Debug.LogError("[CFreeModeSession] Build Settings에 씬이 없습니다: " + path);
            return;
        }

        StageID = 0;
        SceneManager.LoadScene(buildIndex);
    }
}
