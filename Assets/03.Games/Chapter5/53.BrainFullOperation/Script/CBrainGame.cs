using UnityEngine;

public class CBrainGame : CMiniGame
{
    #region 인스펙터
    [SerializeField] private CBrainQuestionDataSO[] _questions;
    [SerializeField] private CBrainDogMove _dogMove;
    [SerializeField] private CBrainDoorMove _doorMove;

    [SerializeField] private CBrainQuestionUI _questionUI;
    #endregion

    #region 내부 변수
    private CBrainQuestionDataSO _currentQuestion;
    #endregion

    private void OnEnable()
    {
        _condition = EGameCondition.None;

        _dogMove.onAnswerSelected += CheckAnswer;
        _dogMove.onHitWall += LossGame;

        StartGame();
    }

    private void OnDisable()
    {
        _dogMove.onAnswerSelected -= CheckAnswer;
        _dogMove.onHitWall -= LossGame;
    }

    
    public override void StartGame()
    {
        _condition = EGameCondition.Ready;

        _dogMove.enabled = false;
        _doorMove.enabled = false;

        _dogMove.ResetPosition();
        _doorMove.ResetPosition();

        if (!SelectQuestion())
        {
            return;
        }

        _dogMove.enabled = true;
        _doorMove.enabled = true;

        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready)
        {
            return;
        }

        _condition = EGameCondition.Playing;
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;

        _questionUI.Clear();
        Debug.Log("Win");

        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;

        _questionUI.Clear();
        Debug.Log("Loss");

        NotifyGameEnd(false);
    }


    private bool SelectQuestion()
    {
        _currentQuestion = null;

        if (_questions == null || _questions.Length == 0)
        {
            Debug.LogError("등록된 문제가 없습니다.");
            return false;
        }

        int index = Random.Range(0, _questions.Length);

        _currentQuestion = _questions[index];

        if (_currentQuestion == null)
        {
            Debug.LogError("문제 SO가 연결되지 않았습니다.");
            return false;
        }

        _questionUI.SetQuestion(_currentQuestion);

        Debug.Log($"현재 문제 : {_currentQuestion.Question}");

        return true;
    }

    private void CheckAnswer(EBrainAnswer selectedAnswer)
    {
        if (_condition != EGameCondition.Playing || _currentQuestion == null)
        {
            return;
        }

        if (selectedAnswer == _currentQuestion.CorrectAnswer)
        {
            Debug.Log("정답");
            WinGame();
        }
        else
        {
            Debug.Log("오답");
            LossGame();
        }
    }


}