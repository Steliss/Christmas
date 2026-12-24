using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ChapterStoryPlayer : MonoBehaviour, IPointerClickHandler
{
    [System.Serializable]
    public struct Line
    {
        public string speaker;
        [TextArea] public string text;
    }

    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogueText;
    [System.Serializable]
    public class Chapter
    {
        public int stageID;
        public string decorationID;
        public Sprite background;
        public Sprite ornament;
        public Line[] lines;
    }
    [SerializeField] private Chapter[] chapters;
    [SerializeField] private int previewChapter = 1;
    private Line[] lines;
    private Chapter selected;
    private bool earned;
    private int chapterID;
    private UnityEngine.UI.Image reward;

    private void Awake()
    {
        chapterID = ChapterStoryLink.EnterStory(previewChapter, out earned);
        selected = System.Array.Find(chapters ?? new Chapter[0], c => c != null && c.stageID == chapterID);
        if (selected == null || selected.lines == null || selected.lines.Length == 0)
        {
            if (earned && chapterID >= 1 && chapterID <= 10)
            {
                selected = new Chapter { stageID = chapterID, decorationID = ChapterRoute.Ornament(chapterID) };
                lines = new[] { new Line { speaker = "안내", text = $"{chapterID}장 클리어! 로비에서 새 장식품을 트리에 달아 주세요." } };
                return;
            }
            earned = false;
            lines = new[] { new Line { speaker = "안내", text = chapterID + "장 스토리가 아직 등록되지 않았습니다. 로비로 돌아갑니다." } };
            Debug.LogWarning(lines[0].text, this);
            return;
        }
        lines = selected.lines;
        if (selected.background) GetComponent<UnityEngine.UI.Image>().sprite = selected.background;
        if (selected.ornament)
        {
            var go = new GameObject("RewardPreview", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(transform, false);
            go.transform.SetAsFirstSibling();
            reward = go.GetComponent<UnityEngine.UI.Image>();
            reward.raycastTarget = false;
            reward.sprite = selected.ornament;
            reward.preserveAspect = true;
            reward.rectTransform.sizeDelta = new Vector2(340, 340);
            reward.rectTransform.anchoredPosition = new Vector2(0, 130);
            reward.enabled = false;
        }
    }
    [SerializeField] private string sceneAfterStory;
    [SerializeField, Min(1f)] private float charactersPerSecond = 25f;
    [SerializeField] private GameObject logPanel;
    [SerializeField] private TMP_Text logText;
    [SerializeField] private TMP_Text autoButtonText;
    [SerializeField] private TMP_Text skipButtonText;
    [SerializeField, Min(0.1f)] private float autoDelay = 1.5f;
    [SerializeField, Min(0.05f)] private float skipInterval = 0.18f;

    private enum PlaybackMode { Manual, Auto, Skip }

    private PlaybackMode mode;
    private int currentLine;
    private int totalCharacters;
    private int openedFrame;
    private float revealedCharacters;
    private float timer;
    private bool storyFinished;

    private bool IsLogOpen => logPanel != null && logPanel.activeSelf;
    private bool HasLines => lines != null && lines.Length > 0;
    private bool IsLastLine => currentLine == lines.Length - 1;

    private void OnEnable()
    {
        currentLine = 0;
        openedFrame = Time.frameCount;
        storyFinished = false;

        if (logPanel != null)
            logPanel.SetActive(false);

        SetMode(PlaybackMode.Manual);

        if (HasLines)
            ShowLine();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;

        if (IsLogOpen)
        {
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                CloseLog();
            return;
        }

        if (!HasLines || storyFinished || IsLogOpen || Time.frameCount == openedFrame)
            return;


        if (keyboard != null &&
            (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            Advance();
            return;
        }

        float deltaTime = Time.unscaledDeltaTime;

        if (mode == PlaybackMode.Skip)
        {
            if (IsLastLine)
            {
                RevealLine();
                SetMode(PlaybackMode.Manual);
                return;
            }

            timer += deltaTime;
            if (timer >= skipInterval)
            {
                currentLine++;
                ShowLine();
                return;
            }

            int previewCount = Mathf.FloorToInt(timer / skipInterval * 3f) + 1;
            int visibleCount = Mathf.Max(dialogueText.maxVisibleCharacters, Mathf.Min(totalCharacters, previewCount));

            revealedCharacters = visibleCount;
            dialogueText.maxVisibleCharacters = visibleCount;
            return;
        }

        if (dialogueText.maxVisibleCharacters < totalCharacters)
        {
            revealedCharacters += charactersPerSecond * deltaTime;
            dialogueText.maxVisibleCharacters = Mathf.Min(totalCharacters, Mathf.FloorToInt(revealedCharacters));
            return;
        }

        if (mode == PlaybackMode.Auto)
        {
            timer += deltaTime;
            if (timer >= autoDelay)
                Advance();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            Advance();
    }

    public void Advance()
    {
        if (!HasLines || storyFinished || IsLogOpen ||
            Time.frameCount == openedFrame)
            return;

        if (mode == PlaybackMode.Skip)
        {
            SetMode(PlaybackMode.Manual);
            return;
        }

        timer = 0f;
        if (dialogueText.maxVisibleCharacters < totalCharacters)
        {
            RevealLine();
            return;
        }

        if (IsLastLine)
        {
            if (string.IsNullOrWhiteSpace(sceneAfterStory))
                return;

            if (!Application.CanStreamedLevelBeLoaded(sceneAfterStory))
            {
                Debug.LogError("Build Settings에 " + sceneAfterStory + " 씬을 등록하세요.", this);
                SetMode(PlaybackMode.Manual);
                return;
            }
            if (earned && selected != null)
            {
                string id = selected.decorationID?.Trim();
                if (chapterID >= 1 && chapterID <= 10)
                {
                    string expected = chapterID == 1 ? "Ornament_01_paw" : $"Ornament_{chapterID:00}";
                    if (string.IsNullOrEmpty(id) || (chapterID == 1 && id == "Ornament_01"))
                        id = expected;
                }
                ChapterStoryLink.Finish(chapterID, id);
            }
            storyFinished = true;
            SetMode(PlaybackMode.Manual);
            SceneManager.LoadScene(sceneAfterStory);
            return;
        }

        currentLine++;
        ShowLine();
    }

    public void ToggleSkip()
    {
        if (IsLogOpen || storyFinished)
            return;

        SetMode(mode == PlaybackMode.Skip ? PlaybackMode.Manual : PlaybackMode.Skip);
        EventSystem.current?.SetSelectedGameObject(null);
    }

    public void ToggleAuto()
    {
        if (IsLogOpen || storyFinished)
            return;

        SetMode(mode == PlaybackMode.Auto ? PlaybackMode.Manual : PlaybackMode.Auto);
        EventSystem.current?.SetSelectedGameObject(null);
    }

    public void OpenLog()
    {
        if (!HasLines || logPanel == null || logText == null)
            return;

        var history = new StringBuilder();
        int lastReadLine = dialogueText.maxVisibleCharacters < totalCharacters ? currentLine - 1 : currentLine;

        for (int i = 0; i <= lastReadLine; i++)
        {
            history.AppendLine($"{lines[i].speaker}: {lines[i].text}");
            history.AppendLine();
        }

        logText.text = history.Length > 0 ? history.ToString() : "No completed lines yet.";

        logPanel.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(null);
    }

    public void CloseLog()
    {
        logPanel.SetActive(false);
        timer = 0f;
        EventSystem.current?.SetSelectedGameObject(null);
    }

    private void SetMode(PlaybackMode newMode)
    {
        mode = newMode;
        timer = 0f;

        if (autoButtonText != null)
            autoButtonText.text = mode == PlaybackMode.Auto ? "Auto ON" : "Auto";

        if (skipButtonText != null)
            skipButtonText.text = mode == PlaybackMode.Skip ? "Skip ON" : "Skip";
    }

    private void ShowLine()
    {
        if (reward) reward.enabled = IsLastLine;
        timer = 0f;
        revealedCharacters = 0f;
        speakerText.text = lines[currentLine].speaker;
        dialogueText.text = lines[currentLine].text;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();
        totalCharacters = dialogueText.textInfo.characterCount;
    }

    private void RevealLine()
    {
        revealedCharacters = totalCharacters;
        dialogueText.maxVisibleCharacters = totalCharacters;
    }
}