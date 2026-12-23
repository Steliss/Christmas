using UnityEngine;

// GameScene only. The team flow owns time, life, result buttons and retries.
[DisallowMultipleComponent]
public sealed class MiniGameFlowHUD : MonoBehaviour
{
    [SerializeField] private CGameFlowManager flow;
    [SerializeField] private MiniGameHUD hud;
    [SerializeField] private BoardWorldView board;
    [SerializeField] private string firstChapterTitle = "놀이";
    [Header("PuzzleGame")]
    [SerializeField] private string puzzleGuide = "퍼즐을 맞춰!";
    [SerializeField] private string puzzleInput = "마우스";
    private int cleared;
    private int total;

    private void OnEnable()
    {
        if (!flow) flow = FindFirstObjectByType<CGameFlowManager>();
        if (!hud) hud = GetComponentInChildren<MiniGameHUD>(true);
        if (!board) board = GetComponentInChildren<BoardWorldView>(true);
        if (!flow || !hud || !hud.IsConfigured())
        {
            Debug.LogError("MiniGameFlowHUD: GameFlowManager와 HUDPanel의 MiniGameHUD 연결을 확인하세요.", this);
            enabled = false;
            return;
        }
        flow.OnStageStarted += StageStarted;
        flow.OnMiniGameStarted += GameStarted;
        flow.OnLifeChanged += hud.SetLives;
        flow.OnTimerUpdated += hud.SetTime;
        flow.OnMiniGameEnded += GameEnded;
        flow.OnStageEnded += StageEnded;
    }

    private void OnDisable()
    {
        if (board) board.SetRugView(false);
        if (!flow || !hud) return;
        flow.OnStageStarted -= StageStarted;
        flow.OnMiniGameStarted -= GameStarted;
        flow.OnLifeChanged -= hud.SetLives;
        flow.OnTimerUpdated -= hud.SetTime;
        flow.OnMiniGameEnded -= GameEnded;
        flow.OnStageEnded -= StageEnded;
    }

    private void StageStarted(StageSO stage)
    {
        cleared = 0;
        total = Mathf.Max(1, stage.GetMiniGameCount());
        if (board) board.SetRugView(false);
        hud.SetChapter(stage.StageID, stage.StageID == 1 && !string.IsNullOrWhiteSpace(firstChapterTitle)
            ? firstChapterTitle : stage.StageName);
        hud.SetProgress(0f);
        hud.SetTime(0f);
        hud.SetGuide("", "");
    }

    private void GameStarted(MiniGameSO game)
    {
        bool rug = game.MiniGameID == "MiniGame0504" || game.MiniGameName == "CleaningRug";
        bool balance = game.MiniGameID == "MiniGame0505" || game.MiniGameName == "BalanceGame";
        if (board) board.SetRugView(rug);
        string guide = game.ControlGuide;
        bool puzzle = game.MiniGameName == "PuzzleGame" || game.MiniGameID == "PuzzleGame" ||
            game.name == "PuzzleGame" || guide?.Trim() == "PuzzleGame";
        if (puzzle)
        {
            if (string.IsNullOrWhiteSpace(guide) || guide.Trim() == "PuzzleGame")
                guide = puzzleGuide;
            hud.SetGuide(guide, puzzleInput);
            return;
        }
        if (string.IsNullOrWhiteSpace(guide))
            guide = rug ? "카펫을 청소해!" : balance ? "균형을 잡아!" : game.MiniGameName;
        hud.SetGuide(guide, rug ? "WASD" : balance ? "A / D" : "");
    }

    private void GameEnded(MiniGameSO game, bool success)
    {
        if (!success) return;
        cleared++;
        hud.SetProgress(Mathf.Clamp01((float)cleared / total));
    }

    private void StageEnded(StageSO stage)
    {
        if (board) board.SetRugView(false);
        hud.SetTime(0f);
        hud.SetProgress(1f);
        hud.SetGuide("", "");
    }
}