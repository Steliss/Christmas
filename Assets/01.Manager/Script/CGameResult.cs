using System;
using UnityEngine;
using TMPro;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;

public class CGameResult : MonoBehaviour
{
    [Header("Screen")]
    [SerializeField] private GameObject _resultView;
    [SerializeField] private TMP_Text _message;

    [Header("Button")]
    [SerializeField] private Button _nextBt;
    [SerializeField] private TMP_Text _buttonText;


    public async UniTask ShowResult(bool isSuccess, bool timeOut, CancellationToken token, bool isGameover = false)
    {
        if(isGameover == false)
        {
            _message.text = isSuccess ? "Success" : timeOut ? "Time Over!" : "Failure";

            _buttonText.text = isSuccess ? "Next" : "Retry";

            _resultView.SetActive(true);

        }

        else
        {
            _message.text = "Game Over! Please Restart Game";

            _buttonText.text = isGameover ? "Restart" : "None";

            _resultView.SetActive(true);
        }


        try
        {
            await _nextBt.OnClickAsync(token);
        }

        catch (OperationCanceledException)
        {
            return;
        }

        finally
        {
            if (_resultView != null)
            {
                _resultView.SetActive(false);
            }
        }
    }



}
