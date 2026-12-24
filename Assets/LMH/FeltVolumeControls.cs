using UnityEngine;
using UnityEngine.UI;

public sealed class FeltVolumeControls : MonoBehaviour
{
    [SerializeField] private Slider master;
    [SerializeField] private Slider bgm;
    [SerializeField] private Slider se;
    private bool dirty;
    [System.Serializable]
    private struct Volumes
    {
        public float _masterVolume, _bgmVolume, _sfxVolume;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyInitialSettings()
    {
        var saved = CSaveManager.LoadSettings();
        if (saved == null) return;
        AudioListener.volume = Mathf.Clamp01(saved.MasterVolume);
        var audio = AudioManager.Instance;
        if (!audio) return;
        audio.SetBgmVolume(saved.BGMVolume);
        audio.SetSeVolume(saved.SFXVolume);
    }

    private void Store()
    {
        if (!dirty || !music || !effects) return;
        var values = new Volumes
        {
            _masterVolume = AudioListener.volume,
            _bgmVolume = music.volume,
            _sfxVolume = effects.volume
        };
        var settings = JsonUtility.FromJson<CSettingsData>(JsonUtility.ToJson(values));
        if (CSaveManager.SaveSettings(settings)) dirty = false;
    }

    private void OnApplicationPause(bool paused) { if (paused) Store(); }
    private void OnApplicationQuit() => Store();

    private AudioManager manager;
    private AudioSource music;
    private AudioSource effects;

    private void OnEnable()
    {
        manager = AudioManager.Instance;
        if (!manager) manager = FindObjectOfType<AudioManager>();
        music = Source("BGM");
        effects = Source("SE");
        master.SetValueWithoutNotify(AudioListener.volume);
        bgm.interactable = music != null;
        se.interactable = effects != null;
        if (music) bgm.SetValueWithoutNotify(music.volume);
        if (effects) se.SetValueWithoutNotify(effects.volume);
        master.onValueChanged.AddListener(SetMaster);
        bgm.onValueChanged.AddListener(SetMusic);
        se.onValueChanged.AddListener(SetEffects);
    }

    private AudioSource Source(string childName)
    {
        if (!manager) return null;
        Transform child = manager.transform.Find(childName);
        return child ? child.GetComponent<AudioSource>() : null;
    }

    private void OnDisable()
    {
        Store();
        master.onValueChanged.RemoveListener(SetMaster);
        bgm.onValueChanged.RemoveListener(SetMusic);
        se.onValueChanged.RemoveListener(SetEffects);
    }

    private void SetMaster(float value) { dirty = true; AudioListener.volume = value; }
    private void SetMusic(float value) { dirty = true; if (manager && music) manager.SetBgmVolume(value); }
    private void SetEffects(float value) { dirty = true; if (manager && effects) manager.SetSeVolume(value); }
}
