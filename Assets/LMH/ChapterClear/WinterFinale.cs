using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public sealed class WinterFinale : MonoBehaviour
{
    const string Folder = "WinterFinale/";
    RawImage pose, badge, fade;
    readonly RawImage[] lights = new RawImage[62];
    VideoPlayer player;
    bool held;
    float releaseAt;
    public void HoldForStory()
    {
        if (!fade) return;
        fade.transform.SetAsLastSibling();
        fade.color = Color.black;
        fade.gameObject.SetActive(true);
        releaseAt = Time.realtimeSinceStartup + 8f;
    }
    public void ReleaseStoryCover()
    {
        if (releaseAt <= 0f) return;
        releaseAt = 0f;
        if (fade) fade.gameObject.SetActive(false);
    }
    void Update()
    {
        if (releaseAt > 0f && Time.realtimeSinceStartup >= releaseAt)
            ReleaseStoryCover();
    }
    void OnDisable() => ReleaseStoryCover();
    public static int Completed { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetFlag() => Completed = 0;
    public static bool Consume(int chapter)
    {
        bool match = chapter > 0 && Completed == chapter;
        ResetFlag();
        return match;
    }
    RawImage Layer(string label, Texture texture, Transform parent)
    {
        var go = new GameObject(label, typeof(RectTransform), typeof(RawImage));
        go.transform.SetParent(parent, false);
        var im = go.GetComponent<RawImage>();
        im.texture = texture;
        im.raycastTarget = false;
        var rt = im.rectTransform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return im;
    }
    public void Begin(VideoPlayer video, int chapter, AudioClip music, bool test)
    {
        ReleaseStoryCover();
        player = video;
        held = false;
        if (!pose)
        {
            pose = Layer("Final pose", Resources.Load<Texture2D>(Folder + "Cheer"), video.transform);
            var star = Resources.Load<Texture2D>(Folder + "Star");
            var snow = Resources.Load<Texture2D>(Folder + "Snow");
            for (int i = 0; i < lights.Length; i++) lights[i] = Layer("Spark", i % 3 == 0 ? snow : star, pose.transform);
            badge = Layer("Chapter", null, pose.transform);
            fade = Layer("Fade", Texture2D.whiteTexture, video.transform.root);
            fade.raycastTarget = true;
        }
        badge.texture = Resources.Load<Texture2D>(Folder + "Badge" + chapter);
        if (!badge.texture || !pose.texture) Debug.LogError("Check WinterFinale/Resources and StageID 1..10");
        fade.transform.SetAsLastSibling();
        fade.gameObject.SetActive(true);
        pose.gameObject.SetActive(true);
        Tick(0);
        if (!test && AudioManager.Instance)
        {
            AudioManager.Instance.StopBgm();
            if (music) AudioManager.Instance.PlayBgm(music, false);
        }
    }
    public void Tick(float t)
    {
        if (!pose) return;
        if (!held && t >= 1.7f) { held = true; if (player) player.Pause(); }
        pose.color = new Color(1, 1, 1, held ? 1 : 0);
        float h = pose.rectTransform.rect.height;
        for (int i = 0; i < lights.Length; i++)
        {
            float a = t - 1.15f - i % 13 * .1f;
            var light = lights[i];
            light.enabled = a > 0 && a < 2.45f;
            if (!light.enabled) continue;
            float radius = Mathf.Min(1, a * 1.55f);
            var rt = light.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(.5f + .48f * Mathf.Sin(i * 2.4f) * radius, .52f + .39f * Mathf.Cos(i * 2.4f) * radius - a * a * .11f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.one * (h / 356 * (7 + i % 10) * Mathf.Sin(Mathf.PI * a / 2.45f));
            rt.localRotation = Quaternion.Euler(0, 0, a * (i % 2 == 0 ? 45 : -45));
        }
        float u = Mathf.Clamp01((t - 2) * 2) - 1;
        var b = badge.rectTransform;
        b.anchorMin = b.anchorMax = new Vector2(.5f, .2f);
        b.anchoredPosition = Vector2.zero;
        float w = Mathf.Min(pose.rectTransform.rect.width * .615f, h * 1.26f);
        b.sizeDelta = new Vector2(w, w / 4);
        b.localScale = Vector3.one * Mathf.Max(0, 1 + 2.7f * u * u * u + 1.7f * u * u);
        fade.color = new Color(0, 0, 0, Mathf.Clamp01(t - 4));
    }
    public void Finish(int id, bool completed)
    {
        if (pose) pose.gameObject.SetActive(false);
        if (fade) fade.gameObject.SetActive(false);
        Completed = completed ? id : 0;
    }
    void OnDestroy() { if (fade) Destroy(fade.gameObject); if (pose) Destroy(pose.gameObject); }
}