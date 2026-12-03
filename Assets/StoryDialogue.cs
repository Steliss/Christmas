using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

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

    private int currentLine;
    [SerializeField, Min(1f)] private float charactersPerSecond = 25f;
    private int totalCharacters;
    private float revealedCharacters;

    private void OnEnable()
    {
        currentLine = 0;
        if (lines != null && lines.Length > 0)
            ShowLine();
    }

    public void Advance()
    {
        if (lines == null || lines.Length == 0)
            return;

        if (dialogueText.maxVisibleCharacters < totalCharacters)
        {
            revealedCharacters = totalCharacters;
            dialogueText.maxVisibleCharacters = totalCharacters;
            return;
        }

        if (currentLine + 1 >= lines.Length)
            return;

        currentLine++;
        ShowLine();
    }

    private void ShowLine()
    {
        speakerText.text = lines[currentLine].speaker;
        dialogueText.text = lines[currentLine].text;
        revealedCharacters = 0f;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();
        totalCharacters = dialogueText.textInfo.characterCount;
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) Advance();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null && (keyboard.spaceKey.wasPressedThisFrame 
            || keyboard.enterKey.wasPressedThisFrame 
            || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            Advance();
            return;
        }

        if (dialogueText.maxVisibleCharacters >= totalCharacters) return;

        revealedCharacters += charactersPerSecond * Time.unscaledDeltaTime;
        dialogueText.maxVisibleCharacters = Mathf.Min(totalCharacters, Mathf.FloorToInt(revealedCharacters));
    }
}