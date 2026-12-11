using System;
using UnityEngine;
using TMPro;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;

public class CGameResult : MonoBehaviour
{
    [SerializeField] private GameObject _resultView;
    [SerializeField] private TMP_Text _message;
    [SerializeField] private Button _nextStage;
            
    public async UniTask ShowResult(bool isSuccess, bool timeOut, CancellationToken token)
    {
        _message.text = isSuccess ? "Success" : timeOut ? "Time Over!" : "Failure";
        _resultView.SetActive(true);

        try
        {
            await _nextStage.OnClickAsync(token);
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
