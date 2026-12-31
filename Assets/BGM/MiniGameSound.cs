using UnityEngine.InputSystem;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class MiniGameSound : MonoBehaviour
{
    private enum Trigger { 직접호출, 진행도증가, 이동, 회전 }

    [System.Serializable]
    private class Sound
    {
        public string key;
        public AudioClip clip;
        public Trigger trigger;
        [Tooltip("이동 또는 회전할 오브젝트만 연결합니다.")]
        public Transform target;
        [Tooltip("이동 거리(월드 단위) 또는 회전 각도(도)")]
        [Min(0.0001f)] public float step = 0.1f;
        [Min(0)] public float cooldown = 0.15f;

        private Vector3 position;
        private Quaternion rotation;
        private float nextTime;

        public void Reset()
        {
            nextTime = 0;
            Capture();
        }

        private void Capture()
        {
            if (!target) return;
            position = target.position;
            rotation = target.rotation;
        }

        public void Check(bool advanced)
        {
            if (trigger == Trigger.직접호출) return;
            if (trigger == Trigger.진행도증가)
            {
                if (advanced) Play();
                return;
            }
            if (!target || !target.gameObject.activeInHierarchy) return;
            float change = trigger == Trigger.이동
                ? Vector3.Distance(position, target.position)
                : Quaternion.Angle(rotation, target.rotation);
            if (change < Mathf.Max(step, 0.0001f)) return;
            Capture();
            Play();
        }

        public void Play()
        {
            if (!clip || !AudioManager.Instance || Time.time < nextTime) return;
            AudioManager.Instance.PlaySe(clip);
            nextTime = Time.time + cooldown;
        }
    }

    [SerializeField] private AudioClip bgm;
    [SerializeField] private Sound[] se = new Sound[0];

    private CGameFlowManager flow;
    private CMiniGame game;
    private MiniGameSO activeGame;
    public enum MusicMode { 자동, 챕터유지, 전용음악, 무음 }
    [SerializeField] private MusicMode mode;
    internal bool Silence => mode == MusicMode.무음;
    internal AudioClip Music => mode == MusicMode.챕터유지 || Silence ? null : bgm;

    [System.Serializable]
    private sealed class MouseSlots
    {
        public RectTransform area;
        public Camera areaCamera;
        public AudioClip click, down, hold, release, dragStart, dragging, dragEnd, hover;
        [Min(1)] public float dragPixels = 10;
        [Min(0)] public float holdDelay = 0.22f;
    }
    [SerializeField] private MouseSlots mouse = new MouseSlots();
    private bool pressed, dragged, inside;
    private Vector2 origin;
    private float pressedAt;
    private AudioSource loop;

    private static void OneShot(AudioClip clip)
    {
        if (clip && AudioManager.Instance) AudioManager.Instance.PlaySe(clip);
    }

    private void Loop(AudioClip clip)
    {
        var owner = ChapterBgmManager.Active;
        if (!clip || !owner)
        {
            if (loop && loop.clip) { loop.Stop(); loop.clip = null; }
            return;
        }
        if (!loop) loop = owner.NewLoop(transform);
        owner.SyncLoop(loop);
        if (loop.clip == clip && loop.isPlaying) return;
        loop.clip = clip;
        loop.Play();
    }

    private void CancelMouse()
    {
        pressed = dragged = inside = false;
        Loop(null);
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) { CancelMouse(); CancelKeys(); }
    }

    private void ReadMouse()
    {
        var device = UnityEngine.InputSystem.Mouse.current;
        if (device == null || !Application.isFocused) { CancelMouse(); return; }
        var point = device.position.ReadValue();
        bool over = !mouse.area || (mouse.area.gameObject.activeInHierarchy &&
            RectTransformUtility.RectangleContainsScreenPoint(mouse.area, point, mouse.areaCamera));
        if (over && !inside && mouse.area) OneShot(mouse.hover);
        inside = over;
        var button = device.leftButton;
        if (button.wasPressedThisFrame && over)
        {
            pressed = true;
            dragged = false;
            origin = point;
            pressedAt = Time.time;
            OneShot(mouse.down);
        }
        if (!pressed) return;
        if (!dragged && Vector2.Distance(point, origin) >= Mathf.Max(1f, mouse.dragPixels))
        {
            dragged = true;
            OneShot(mouse.dragStart);
        }
        if (button.wasReleasedThisFrame || !button.isPressed)
        {
            Loop(null);
            if (dragged) OneShot(mouse.dragEnd);
            else if (over) OneShot(mouse.click);
            OneShot(mouse.release);
            pressed = dragged = false;
            return;
        }
        Loop(dragged ? mouse.dragging : Time.time - pressedAt >= mouse.holdDelay ? mouse.hold : null);
    }

    public enum KeyPreset
    {
        스페이스, WASD, 방향키, WASD와방향키, 숫자전체, 상단숫자, 오른쪽숫자패드,
        알파벳, 모든키, 직접선택
    }

    [System.Serializable]
    private sealed class KeyGroup
    {
        public KeyPreset preset;
        public Key[] keys = new Key[0];
        public AudioClip down, hold, up;
        [Min(0)] public float cooldown = 0.04f;

        private AudioSource channel;
        private bool held;
        private float nextTime;

        public bool Matches(Key key)
        {
            if (key == Key.None || key == Key.Escape || key == Key.IMESelected) return false;
            bool wasd = key == Key.W || key == Key.A || key == Key.S || key == Key.D;
            bool arrow = key == Key.LeftArrow || key == Key.RightArrow ||
                         key == Key.UpArrow || key == Key.DownArrow;
            int k = (int)key;
            bool top = k >= (int)Key.Digit1 && k <= (int)Key.Digit0;
            bool pad = k >= (int)Key.Numpad0 && k <= (int)Key.Numpad9;
            switch (preset)
            {
                case KeyPreset.스페이스: return key == Key.Space;
                case KeyPreset.WASD: return wasd;
                case KeyPreset.방향키: return arrow;
                case KeyPreset.WASD와방향키: return wasd || arrow;
                case KeyPreset.숫자전체: return top || pad;
                case KeyPreset.상단숫자: return top;
                case KeyPreset.오른쪽숫자패드: return pad;
                case KeyPreset.알파벳: return k >= (int)Key.A && k <= (int)Key.Z;
                case KeyPreset.모든키: return true;
                default: return keys != null && System.Array.IndexOf(keys, key) >= 0;
            }
        }

        public void Read(Keyboard keyboard, Transform root)
        {
            bool hit = false, anyHeld = false;
            var controls = keyboard.allKeys;
            for (int i = 0; i < controls.Count; i++)
            {
                var control = controls[i];
                if (!Matches(control.keyCode)) continue;
                hit |= control.wasPressedThisFrame;
                anyHeld |= control.isPressed;
                if (hit && anyHeld) break;
            }

            if (hit && Time.time >= nextTime)
            {
                OneShot(down);
                nextTime = Time.time + cooldown;
            }
            if (!anyHeld && (held || hit)) OneShot(up);
            held = anyHeld;
            var owner = ChapterBgmManager.Active;
            if (held && hold && owner)
            {
                if (!channel)
                {
                    channel = owner.NewLoop(root);
                    channel.gameObject.name = "Keyboard SE";
                }
                owner.SyncLoop(channel);
                if (channel.clip != hold || !channel.isPlaying)
                {
                    channel.clip = hold;
                    channel.Play();
                }
            }
            else StopLoop();
        }

        private void StopLoop()
        {
            if (channel && channel.clip) { channel.Stop(); channel.clip = null; }
        }

        public void Cancel()
        {
            held = false;
            nextTime = 0;
            StopLoop();
        }
    }

    [SerializeField] private KeyGroup[] keyboardSE = new KeyGroup[0];
    private int keyFrame = -1;

    private void ReadKeys()
    {
        if (keyboardSE.Length == 0 || keyFrame == Time.frameCount) return;
        keyFrame = Time.frameCount;
        var device = Keyboard.current;
        if (device == null || !Application.isFocused || Time.timeScale <= 0f)
        {
            CancelKeys();
            return;
        }
        foreach (var group in keyboardSE) group?.Read(device, transform);
    }

    private void CancelKeys()
    {
        foreach (var group in keyboardSE) group?.Cancel();
    }

    private float progress;
    private bool initialized;

    private void OnEnable()
    {
        game = GetComponent<CMiniGame>();
        flow = FindFirstObjectByType<CGameFlowManager>();
        if (!flow) return;
        flow.OnMiniGameStarted += Begin;
        flow.OnMiniGameEnded += Finish;
    }

    private void Begin(MiniGameSO data)
    {
        if (!data || activeGame || data.MiniGameID != gameObject.name) return;
        activeGame = data;
        initialized = false;
        progress = 0;
        foreach (var sound in se) sound?.Reset();
    }

    private void LateUpdate()
    {
        if (!activeGame) return;
        ReadKeys();
        if (Time.timeScale <= 0f) { CancelMouse(); return; }
        ReadMouse();
        if (!initialized)
        {
            initialized = true;
            progress = game ? game.CurrentValue : 0;
            foreach (var sound in se) sound?.Reset();
            return;
        }
        CheckProgress(false);
    }

    private void CheckProgress(bool finishing)
    {
        float value = game ? game.CurrentValue : 0;
        bool advanced = value > progress;
        progress = value;
        foreach (var sound in se)
            if (sound != null && (!finishing || sound.trigger == Trigger.진행도증가))
                sound.Check(advanced);
    }

    public void PlaySe(string key)
    {
        if (!activeGame || Time.timeScale <= 0f || string.IsNullOrEmpty(key)) return;
        foreach (var sound in se)
            if (sound != null && sound.key == key)
            {
                sound.Play();
                return;
            }
    }

    private void Finish(MiniGameSO data, bool won)
    {
        if (!activeGame || data != activeGame) return;
        ReadKeys();
        var device = UnityEngine.InputSystem.Mouse.current;
        if (pressed && device != null && device.leftButton.wasReleasedThisFrame && Time.timeScale > 0f)
            ReadMouse();
        if (initialized) CheckProgress(true);
        Stop();
    }

    private void Stop()
    {
        activeGame = null;
        CancelKeys();
        CancelMouse();
    }

    private void OnDisable()
    {
        if (flow)
        {
            flow.OnMiniGameStarted -= Begin;
            flow.OnMiniGameEnded -= Finish;
        }
        flow = null;
        Stop();
    }
}
