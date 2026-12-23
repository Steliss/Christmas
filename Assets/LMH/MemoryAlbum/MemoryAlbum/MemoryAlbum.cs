using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MemoryAlbum : MonoBehaviour
{
    [Serializable]
    public class Page
    {
        public string title;
        public Sprite photo;
        public string date;
        [TextArea(2, 5)] public string description;
        public bool pauseBgm;
    }
    public Page[] pages = new Page[10];
    public Sprite lockSprite, arrowSprite;
    public TMP_FontAsset koreanFont;
    public bool arrangeOnPlay = true;

#if UNITY_EDITOR
    static Sprite Lookup(string key)
    {
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets(key + " t:Texture2D", new[] { "Assets" }))
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) != key) continue;
            foreach (var asset in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path))
                if (asset is Sprite s) return s;
        }
        return null;
    }

    void Reset() { FillMissing(); }

    [ContextMenu("Fill Missing Memories")]
    void FillMissing()
    {
        if (Application.isPlaying) return;
        UnityEditor.Undo.RecordObject(this, "Fill missing album art");
        string[] names = { "놀이", "미용", "일하는 날", "훈련", "사랑", "정리", "여행가는 날", "고독", "선물", "그리움" };
        if (pages == null || pages.Length < 10) Array.Resize(ref pages, 10);
        for (int i = 0; i < 10; i++)
        {
            var p = pages[i] ?? (pages[i] = new Page());
            if (string.IsNullOrWhiteSpace(p.title)) p.title = names[i];
            if (!p.photo) p.photo = Lookup($"Memory_{i + 1:00}");
            if (!p.photo) Debug.LogWarning($"Memory_{i + 1:00} 사진을 Pages에 연결해주세요.", this);
        }
        if (!koreanFont)
        {
            foreach (string guid in UnityEditor.AssetDatabase.FindAssets("GowunBatang t:TMP_FontAsset", new[] { "Assets" }))
            {
                koreanFont = UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
                if (koreanFont) break;
            }
        }
        if (!lockSprite) lockSprite = Lookup("MemoryLock");
        if (!arrowSprite) arrowSprite = Lookup("MemoryArrow");
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif

    Image small, padlock, photo;
    Button open, prev, next, close;
    TMP_Text title, date, body;
    GameObject panel, backdrop;
    readonly TreeOrnamentSlot[] slots = new TreeOrnamentSlot[10];
    bool initialized;
    int mask, page = -1;
    bool ready, pausedHere, wasOpen;
    AudioManager music;

    T Need<T>(string path) where T : Component
    {
        var t = transform.Find(path);
        var c = t ? t.GetComponent<T>() : null;
        if (!c) throw new InvalidOperationException($"Canvas/{path} + {typeof(T).Name} 확인");
        return c;
    }

    void Start()
    {
        try
        {
            small = Need<Image>("MemoryImage/PhotoPreview");
            padlock = Need<Image>("MemoryImage/LockIcon");
            open = Need<Button>("MemoryImage/ViewMemory");
            panel = Need<Transform>("MemoryPopup").gameObject;
            backdrop = Need<Transform>("MemoryBackdrop").gameObject;
            photo = Need<Image>("MemoryPopup/PhotoImage");
            title = Need<TMP_Text>("MemoryPopup/MemoryTitle");
            date = Need<TMP_Text>("MemoryPopup/DateText");
            body = Need<TMP_Text>("MemoryPopup/MemoryDescription");
            prev = Need<Button>("MemoryPopup/PreviousButton");
            next = Need<Button>("MemoryPopup/NextButton");
            close = Need<Button>("MemoryPopup/CloseButton");
            if (!lockSprite || !arrowSprite || pages == null || pages.Length < 10)
                throw new InvalidOperationException("MemoryAlbum > Fill Missing Memories 실행 후 스프라이트를 확인해주세요.");
        }
        catch (InvalidOperationException ex)
        {
            Debug.LogError(ex.Message, this); enabled = false; return;
        }
        panel.SetActive(false);
        backdrop.SetActive(false);
        padlock.sprite = lockSprite;
        padlock.type = Image.Type.Simple;
        padlock.enabled = true;
        small.type = photo.type = Image.Type.Simple;
        padlock.preserveAspect = small.preserveAspect = photo.preserveAspect = true;
        padlock.raycastTarget = small.raycastTarget = photo.raycastTarget = false;
        padlock.transform.SetAsLastSibling();
        foreach (Button b in new[] { prev, next })
        {
            var im = b.GetComponent<Image>();
            if (im) { im.sprite = arrowSprite; im.type = Image.Type.Simple; im.preserveAspect = true; }
            var label = b.GetComponentInChildren<TMP_Text>(true);
            if (label) label.gameObject.SetActive(false);
        }
        prev.transform.localScale = new Vector3(-1, 1, 1);
        next.transform.localScale = Vector3.one;
        if (arrangeOnPlay) Arrange();
        for (int i = 0; i < 10; i++)
        {
            var t = transform.Find($"TreeImage/OrnamentGroup/Ornament_{i + 1:00}");
            if (t) slots[i] = t.GetComponent<TreeOrnamentSlot>();
            if (!slots[i]) Debug.LogWarning($"Ornament_{i + 1:00} 슬롯이 없어 해당 추억은 잠깁니다.", this);
        }
        open.onClick.AddListener(Open);
        close.onClick.AddListener(Close);
        prev.onClick.AddListener(Back);
        next.onClick.AddListener(Forward);
        ready = true;
        Refresh(0);
    }

    static void Place(Component c, float x, float y, float w, float h)
    {
        RectTransform rt = (RectTransform)c.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, y);
    }
    void Arrange()
    {
        Place(padlock, 0, 0, 140, 140);
        Place(photo, -330, 0, 400, 560);
        Place(prev, -587, 0, 80, 80); Place(next, -73, 0, 80, 80);
        Place(title, 287, 203, 510, 86); Place(date, 287, 119, 510, 54);
        Place(body, 287, -33, 510, 226); Place(close, 420, -246, 220, 64);
        if (koreanFont) { title.font = koreanFont; body.font = koreanFont; date.font = koreanFont; }
        title.fontSize = 46; date.fontSize = 26; body.fontSize = 30;
        title.color = new Color32(255, 220, 158, 255);
        date.color = new Color32(231, 196, 161, 255);
        body.color = new Color32(255, 241, 220, 255);
        title.alignment = date.alignment = TextAlignmentOptions.MidlineLeft;
        body.alignment = TextAlignmentOptions.TopLeft;
        body.enableWordWrapping = true;
        body.overflowMode = TextOverflowModes.Ellipsis;
    }

    void LateUpdate()
    {
        if (!ready) return;
        int bits = 0;
        for (int i = 0; i < 10; i++)
        {
            var p = pages[i];
            if (p == null || !p.photo) continue;
            if (slots[i] && slots[i].IsPlaced) bits |= 1 << i;
        }
        if (bits != mask)
        {
            bool gained = (bits & ~mask) != 0;
            Refresh(bits);
            if (initialized && gained && !panel.activeInHierarchy) Shine(small, 24);
        }
        initialized = true;
        if (wasOpen != panel.activeInHierarchy)
        {
            wasOpen = panel.activeInHierarchy;
            if (wasOpen && page < 0) Close();
            SyncMusic();
        }
    }
    int Seek(int start, int step)
    {
        for (int i = start + step; i >= 0 && i < 10; i += step)
            if ((mask & (1 << i)) != 0) return i;
        return -1;
    }
    void Refresh(int bits)
    {
        mask = bits;
        int latest = Seek(10, -1);
        small.enabled = open.interactable = latest >= 0;
        small.sprite = latest >= 0 ? pages[latest].photo : null;
        padlock.gameObject.SetActive(latest < 0);
        if (latest < 0) { page = -1; Close(); }
        else Show(latest);
    }
    void Show(int i)
    {
        if (i < 0 || (mask & (1 << i)) == 0) return;
        page = i;
        var p = pages[i];
        photo.sprite = p.photo;
        if (panel.activeInHierarchy) Shine(photo, 12);
        title.text = $"{i + 1}장  {p.title}";
        date.text = p.date ?? "";
        body.text = p.description ?? "";
        prev.interactable = Seek(i, -1) >= 0;
        next.interactable = Seek(i, 1) >= 0;
        SyncMusic();
    }
    void Back() { Show(Seek(page, -1)); }
    void Forward() { Show(Seek(page, 1)); }
    void Open()
    {
        if (mask == 0) { Close(); return; }
        backdrop.SetActive(true); panel.SetActive(true); Show(Seek(10, -1));
    }
    void Close() { ClearStars(); panel.SetActive(false); backdrop.SetActive(false); Resume(); }
    void SyncMusic()
    {
        if (!panel.activeInHierarchy || page < 0 || !pages[page].pauseBgm) { Resume(); return; }
        if (pausedHere) return;
        music = AudioManager.Instance;
        if (music) pausedHere = music.PauseBgm();
    }
    void Resume() { if (pausedHere && music) music.ResumeBgm(); pausedHere = false; }
    public bool sparkles = true;
    readonly Image[] stars = new Image[24];
    Texture2D glow;
    Sprite gleam;
    Coroutine burst;

    void MakeStar()
    {
        const int n = 64;
        glow = new Texture2D(n, n, TextureFormat.RGBA32, false);
        glow.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float u = Mathf.Abs((x - 31.5f) / 32f), v = Mathf.Abs((y - 31.5f) / 32f);
                float r = u * u + v * v;
                float core = Mathf.Clamp01((1f - u - v - 14f * u * v) * 2.5f);
                float halo = .48f * Mathf.Exp(-6f * r) * Mathf.Clamp01(1 - r);
                glow.SetPixel(x, y, new Color(1f, .69f + .29f * core, .14f + .64f * core, Mathf.Clamp01(core + halo)));
            }
        glow.Apply(false, true);
        gleam = Sprite.Create(glow, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
    }

    void ClearStars()
    {
        if (burst != null) StopCoroutine(burst);
        burst = null;
        foreach (var star in stars) if (star) star.gameObject.SetActive(false);
    }

    void Shine(Image image, int count)
    {
        ClearStars();
        if (!sparkles || !isActiveAndEnabled || !image.isActiveAndEnabled) return;
        if (!gleam) MakeStar();
        for (int i = 0; i < count; i++)
        {
            if (!stars[i])
            {
                var go = new GameObject("Album spark", typeof(RectTransform), typeof(Image));
                stars[i] = go.GetComponent<Image>();
                stars[i].raycastTarget = false;
                stars[i].sprite = gleam;
            }
            var s = stars[i];
            s.gameObject.layer = image.gameObject.layer;
            s.rectTransform.SetParent(image.rectTransform.parent, false);
            s.rectTransform.SetAsLastSibling();
            s.rectTransform.anchorMin = s.rectTransform.anchorMax = ((RectTransform)image.rectTransform.parent).pivot;
            s.gameObject.SetActive(true);
        }
        burst = StartCoroutine(Twinkle(image.rectTransform, count));
    }

    System.Collections.IEnumerator Twinkle(RectTransform area, int count)
    {
        float duration = count > 12 ? 1.25f : .74f;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            if (!area || !area.gameObject.activeInHierarchy || !sparkles) break;
            Rect box = area.rect;
            for (int i = 0; i < count; i++)
            {
                float t = Mathf.Clamp01((elapsed / duration - .32f * ((i * 7) % 13) / 12f) / .68f);
                float pulse = Mathf.Sin(t * Mathf.PI);
                float f = (i + .35f) * 4f / count;
                int edge = (int)f;
                float along = f - edge;
                float x = edge == 0 ? along : edge == 1 ? 1 : edge == 2 ? 1 - along : 0;
                float y = edge == 0 ? 1 : edge == 1 ? 1 - along : edge == 2 ? 0 : along;
                float drift = 12f + 22f * t;
                var p = new Vector3(box.xMin + x * box.width + (x - .5f) * drift,
                                  box.yMin + y * box.height + (y - .5f) * drift + 22 * t, 0);
                var s = stars[i];
                var rt = s.rectTransform;
                rt.position = area.TransformPoint(p);
                float size = (i % 3 == 0 ? 48f : 27f) * (.2f + .8f * pulse);
                rt.sizeDelta = new Vector2(size, size);
                rt.localRotation = Quaternion.Euler(0, 0, 35 * t - 18 + i % 3 * 12);
                s.color = new Color(1, 1, 1, pulse * pulse);
            }
            yield return null;
        }
        foreach (var s in stars) if (s) s.gameObject.SetActive(false);
        burst = null;
    }

    void OnDisable() { ClearStars(); Resume(); wasOpen = false; }
    void OnDestroy()
    {
        foreach (var s in stars) if (s) Destroy(s.gameObject);
        if (gleam) Destroy(gleam);
        if (glow) Destroy(glow);
        if (!ready) return;
        if (open) open.onClick.RemoveListener(Open);
        if (close) close.onClick.RemoveListener(Close);
        if (prev) prev.onClick.RemoveListener(Back);
        if (next) next.onClick.RemoveListener(Forward);
    }
}