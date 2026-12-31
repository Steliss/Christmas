using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource seSource;

    public float SeVolume => seSource != null ? seSource.volume : 1f;

    private bool bgmPaused;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void PlayBgm(AudioClip clip, bool loop = true)
    {
        if (clip == null)
            return;

        bgmSource.loop = loop;

        if (bgmSource.clip == clip && (bgmSource.isPlaying || bgmPaused))
            return;

        bgmPaused = false;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBgm()
    {
        bgmSource.Stop();
        bgmPaused = false;
    }

    public bool PauseBgm()
    {
        if (!bgmSource.isPlaying)
            return false;

        bgmSource.Pause();
        bgmPaused = true;
        return true;
    }

    public void ResumeBgm()
    {
        if (!bgmPaused)
            return;

        bgmSource.UnPause();
        bgmPaused = false;
    }

    public void PlaySe(AudioClip clip)
    {
        if (clip != null && seSource != null)
            seSource.PlayOneShot(clip);
    }

    public void SetBgmVolume(float volume)
    {
        bgmSource.volume = Mathf.Clamp01(volume);
    }

    public void SetSeVolume(float volume)
    {
        seSource.volume = Mathf.Clamp01(volume);
    }
}