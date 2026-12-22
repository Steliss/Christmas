using UnityEngine;
using UnityEngine.UI;

public sealed class FeltVolumeControls : MonoBehaviour
{
    [SerializeField] private Slider master;
    [SerializeField] private Slider bgm;
    [SerializeField] private Slider se;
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
        master.onValueChanged.RemoveListener(SetMaster);
        bgm.onValueChanged.RemoveListener(SetMusic);
        se.onValueChanged.RemoveListener(SetEffects);
    }

    private void SetMaster(float value) { AudioListener.volume = value; }
    private void SetMusic(float value) { if (manager && music) manager.SetBgmVolume(value); }
    private void SetEffects(float value) { if (manager && effects) manager.SetSeVolume(value); }
}
