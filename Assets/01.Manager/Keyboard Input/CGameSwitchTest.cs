using UnityEngine;

public class CGameSwitchTest : MonoBehaviour
{
    [SerializeField] private GameObject _gameA;
    [SerializeField] private GameObject _gameB;

    private void Start()
    {
        _gameA.SetActive(true);
        _gameB.SetActive(false);

        Invoke(nameof(SwitchGame), 5f);
    }

    private void SwitchGame()
    {
        _gameA.SetActive(false);
        _gameB.SetActive(true);

        Debug.Log("GameA → GameB 전환 완료");
    }
}