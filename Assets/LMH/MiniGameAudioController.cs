using System;
using UnityEngine;

public class MiniGameAudioController : MonoBehaviour
{
    [Serializable]
    public class MiniGameSound
    {
        public MiniGameSO miniGame;
        public AudioClip bgm;
    }

    [Header("Game Flow")]
    [SerializeField] private CGameFlowManager gameFlowManager;

    [Header("MiniGame BGM")]
    [SerializeField] private MiniGameSound[] miniGameSounds;

    [Header("Common Sound")]
    [SerializeField] private AudioClip successSe;
    [SerializeField] private AudioClip failureSe;
    [SerializeField] private AudioClip gameOverSe;

    private void OnEnable()
    {
        if (gameFlowManager == null)
        {
            Debug.LogWarning("GameFlowManager가 연결되지 않았습니다.");
            return;
        }

        gameFlowManager.OnMiniGameStarted += PlayMiniGameBgm;
        gameFlowManager.OnMiniGameEnded += PlayResultSound;
        gameFlowManager.OnGameOver += PlayGameOverSound;
    }

    private void OnDisable()
    {
        if (gameFlowManager == null)
            return;

        gameFlowManager.OnMiniGameStarted -= PlayMiniGameBgm;
        gameFlowManager.OnMiniGameEnded -= PlayResultSound;
        gameFlowManager.OnGameOver -= PlayGameOverSound;
    }

    private void PlayMiniGameBgm(MiniGameSO miniGame)
    {
        AudioManager audio = AudioManager.Instance;

        if (audio == null)
        {
            Debug.LogWarning("AudioManager가 존재하지 않습니다.");
            return;
        }

        if (miniGameSounds != null)
        {
            foreach (MiniGameSound sound in miniGameSounds)
            {
                if (sound == null || sound.miniGame != miniGame)
                    continue;

                if (sound.bgm == null)
                    continue;

                audio.PlayBgm(sound.bgm);
                return;
            }
        }

        audio.StopBgm();

        Debug.LogWarning(
            $"{miniGame.MiniGameName}의 BGM이 등록되지 않았습니다."
        );
    }

    private void PlayResultSound(MiniGameSO miniGame, bool isSuccess)
    {
        AudioManager audio = AudioManager.Instance;

        if (audio == null)
            return;

        audio.StopBgm();

        if (isSuccess)
            audio.PlaySe(successSe);
        else
            audio.PlaySe(failureSe);
    }

    private void PlayGameOverSound()
    {
        AudioManager.Instance?.PlaySe(gameOverSe);
    }
}
