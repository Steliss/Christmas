using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StoryDialogue : MonoBehaviour, IPointerClickHandler
{
    [System.Serializable]
    public struct Line
    {
        public string speaker;
        [TextArea] public string text;
    }

    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Line[] lines;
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
        if (CPauseMenu.IsPaused)
            return;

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
            int visibleCount = Mathf.Max(dialogueText.maxVisibleCharacters,Mathf.Min(totalCharacters, previewCount));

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