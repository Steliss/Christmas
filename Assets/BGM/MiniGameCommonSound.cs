using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioManager))]
public sealed class MiniGameCommonSound : MonoBehaviour
{
    [SerializeField] private AudioClip startSE;
    [SerializeField] private AudioClip successSE;
    [SerializeField] private AudioClip failSE;

    private CGameFlowManager flow;
    private MiniGameSO current;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += Loaded;
        Bind();
    }

    private void Loaded(Scene scene, LoadSceneMode mode) => Bind();

    private void Bind()
    {
        var next = FindFirstObjectByType<CGameFlowManager>();
        if (flow && flow == next) return;
        Unbind();
        flow = next;
        if (!flow) return;
        flow.OnMiniGameStarted += Begin;
        flow.OnMiniGameEnded += Finish;
    }

    private void Begin(MiniGameSO game)
    {
        if (!game || current == game || AudioManager.Instance != GetComponent<AudioManager>()) return;
        current = game;
        if (startSE) AudioManager.Instance.PlaySe(startSE);
    }

    private void Finish(MiniGameSO game, bool won)
    {
        if (!current || current != game) return;
        current = null;
        var clip = won ? successSE : failSE;
        if (clip && AudioManager.Instance) AudioManager.Instance.PlaySe(clip);
    }

    private void Unbind()
    {
        if (flow)
        {
            flow.OnMiniGameStarted -= Begin;
            flow.OnMiniGameEnded -= Finish;
        }
        flow = null;
        current = null;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= Loaded;
        Unbind();
    }
}
