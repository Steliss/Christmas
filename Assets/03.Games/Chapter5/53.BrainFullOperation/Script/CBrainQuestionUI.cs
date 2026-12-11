using TMPro;
using UnityEngine;

public class CBrainQuestionUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _questionText;
    [SerializeField] private TMP_Text _answerText;

    public void SetQuestion(CBrainQuestionDataSO questionData)
    {
        if (questionData == null)
        {
            _questionText.text = string.Empty;
            _answerText.text = string.Empty;
            return;
        }

        _questionText.text = questionData.Question;
        _answerText.text = $"A. {questionData.AnswerA}    B. {questionData.AnswerB}";
    }

    public void Clear()
    {
        _questionText.text = string.Empty;
        _answerText.text = string.Empty;
    }
}