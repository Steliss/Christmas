using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class CFreeModeMenu : MonoBehaviour
{
    [SerializeField] private StageDatabaseSO _stageDatabase;
    [SerializeField] private RectTransform _stageList;
    [SerializeField] private Button _stageButtonTemplate;
    [SerializeField] private Text _selectedTitle;
    [SerializeField] private Text _gameCount;
    [SerializeField] private Text _gameList;
    [SerializeField] private ScrollRect _gameScroll;
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _backButton;

    private readonly List<Button> _stageButtons = new List<Button>();
    private readonly List<StageSO> _stages = new List<StageSO>();
    private StageSO _selectedStage;
    private bool _loading;

    private void Awake()
    {
        _playButton.onClick.AddListener(PlaySelectedStage);
        _backButton.onClick.AddListener(CFreeModeSession.OpenTitle);
        _stageButtonTemplate.gameObject.SetActive(false);
        PopulateStages();
    }

    private void Update()
    {
        if (!_loading && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            CFreeModeSession.OpenTitle();
    }

    private void PopulateStages()
    {
        if (_stageDatabase == null || !_stageDatabase.ValidateData())
        {
            _selectedTitle.text = "스테이지 데이터 없음";
            _gameList.text = "StageDatabase를 확인해주세요.";
            _playButton.interactable = false;
            return;
        }

        for (int i = 0; i < _stageDatabase.GetStageCount(); i++)
        {
            StageSO stage = _stageDatabase.GetStageAt(i);
            if (stage == null || stage.GetMiniGameCount() == 0)
                continue;

            Button button = Instantiate(_stageButtonTemplate, _stageList);
            button.name = "Stage_" + stage.StageID.ToString("00");
            button.transform.Find("ChapterLabel").GetComponent<Text>().text = StageLabel(stage);
            button.transform.Find("CountLabel").GetComponent<Text>().text = stage.GetMiniGameCount() + "개 미니게임";
            button.onClick.AddListener(() => SelectStage(stage));
            button.gameObject.SetActive(true);

            _stages.Add(stage);
            _stageButtons.Add(button);
        }

        if (_stages.Count > 0)
        {
            SelectStage(_stages[0]);
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(_stageButtons[0].gameObject);
        }
        else
        {
            _selectedTitle.text = "등록된 스테이지 없음";
            _playButton.interactable = false;
        }
    }

    private static string StageLabel(StageSO stage)
    {
        return stage.StageID == CFreeModeSession.AllGamesStageID
            ? "전체 미니게임"
            : "CHAPTER " + stage.StageID.ToString("00");
    }

    private void SelectStage(StageSO stage)
    {
        _selectedStage = stage;

        string label = StageLabel(stage);
        if (stage.StageID != CFreeModeSession.AllGamesStageID &&
            !string.IsNullOrWhiteSpace(stage.StageName) &&
            !string.Equals(stage.StageName, label, System.StringComparison.OrdinalIgnoreCase))
        {
            label += "  ·  " + stage.StageName;
        }

        _selectedTitle.text = label;
        _gameCount.text = stage.GetMiniGameCount() + "개 게임";
        var names = new StringBuilder();
        for (int i = 0; i < stage.GetMiniGameCount(); i++)
        {
            MiniGameSO minigame = stage.GetMiniGame(i);
            if (minigame == null)
                continue;

            if (names.Length > 0)
                names.AppendLine();
            names.Append((i + 1).ToString("00")).Append("   ").Append(minigame.MiniGameName);
        }

        _gameList.text = names.ToString();
        Canvas.ForceUpdateCanvases();
        RectTransform content = _gameList.rectTransform;
        float height = Mathf.Max(_gameScroll.viewport.rect.height, _gameList.preferredHeight + 24f);
        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        _gameScroll.verticalNormalizedPosition = 1f;
        if (_gameScroll.verticalScrollbar != null)
            _gameScroll.verticalScrollbar.gameObject.SetActive(height > _gameScroll.viewport.rect.height + 1f);

        for (int i = 0; i < _stageButtons.Count; i++)
        {
            Button button = _stageButtons[i];
            ColorBlock colors = button.colors;
            colors.normalColor = _stages[i] == stage
                ? new Color(0.42f, 0.26f, 0.22f, 1f)
                : new Color(0.15f, 0.20f, 0.31f, 0.98f);
            button.colors = colors;
        }

        _playButton.interactable = true;
    }

    public void PlaySelectedStage()
    {
        if (_loading || _selectedStage == null)
            return;

        _loading = CFreeModeSession.PlayStage(_selectedStage.StageID);
    }
}
