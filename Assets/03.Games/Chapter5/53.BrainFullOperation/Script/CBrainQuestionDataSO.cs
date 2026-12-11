using UnityEngine;

public enum EBrainAnswer
{
    A,
    B
}

[CreateAssetMenu(fileName = "NewQuestion", menuName = "MiniGame/Brain/Question")]
public class CBrainQuestionDataSO : ScriptableObject
{
    [SerializeField, TextArea]
    private string _question;

    [SerializeField] private string _answerA;
    [SerializeField] private string _answerB;

    [SerializeField] private EBrainAnswer _correctAnswer;

    public string Question => _question;
    public string AnswerA => _answerA;
    public string AnswerB => _answerB;
    public EBrainAnswer CorrectAnswer => _correctAnswer;
}