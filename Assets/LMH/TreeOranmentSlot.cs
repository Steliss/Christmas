using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if UNITY_EDITOR && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Image))]
[DisallowMultipleComponent]
public sealed class TreeOrnamentSlot : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] string decorationID = "Ornament_01_paw";
    [SerializeField] Sprite emptySlot;
    [SerializeField] TMP_Text statusText;
    [SerializeField, Min(1)] int totalOrnaments = 10;
    [SerializeField] UnityEngine.Events.UnityEvent onPlaced;
#if UNITY_EDITOR
    [SerializeField] bool testWithP;
#endif
    [SerializeField, HideInInspector] TreeOrnamentSlot firstSlot;
    TreeOrnamentSlot[] slots;
    Image icon;
    Sprite paw;
    CSaveData data;
    DataManager owner;
    CSaveData simulated;
    TreeOrnamentSlot rootSlot;
#if UNITY_EDITOR
    static readonly System.Collections.Generic.Dictionary<int, CSaveData> tests =
        new System.Collections.Generic.Dictionary<int, CSaveData>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetTests() => tests.Clear();

    static CSaveData GetTestData(int slot)
    {
        if (!tests.TryGetValue(slot, out var saved))
            tests[slot] = saved = new CSaveData();
        return saved;
    }
#endif

    EDecorationState State()
    {
        var real = data?.GetDecorationState(decorationID) ?? EDecorationState.NotAcquired;
        var extra = simulated?.GetDecorationState(decorationID) ?? EDecorationState.NotAcquired;
        if (real == EDecorationState.Equipped || extra == EDecorationState.Equipped)
            return EDecorationState.Equipped;
        return real == EDecorationState.Acquired ? real : extra;
    }

    public bool IsPlaced => State() == EDecorationState.Equipped;

    void Start()
    {
        if (firstSlot && firstSlot != this) return;
        var group = new System.Collections.Generic.List<TreeOrnamentSlot> { this };
        if (transform.parent)
        {
            foreach (var child in transform.parent.GetComponentsInChildren<TreeOrnamentSlot>())
                if (child != this && child.firstSlot == this && child.enabled) group.Add(child);
        }
        group.Sort((a, b) => string.CompareOrdinal(a.decorationID, b.decorationID));
        slots = group.ToArray();
        owner = FindFirstObjectByType<DataManager>();
        data = owner && owner.CurrentSaveData != null ? owner.CurrentSaveData : ChapterStoryLink.Session;
#if UNITY_EDITOR
        if (testWithP)
            simulated = GetTestData(owner && owner.CurrentSaveData != null ? owner.CurrentSlot : 0);
#endif
        foreach (var slot in slots) slot.Initialize(this);
        if (simulated != null && enabled) Refresh();
    }

    void Initialize(TreeOrnamentSlot root)
    {
        rootSlot = root;
        simulated = root.simulated;
        owner = root.owner;
        data = root.data;
        statusText = root.statusText;
        totalOrnaments = root.totalOrnaments;
        icon = GetComponent<Image>();
        icon.enabled = false;
        paw = icon.sprite;
        if (!emptySlot || !paw || string.IsNullOrWhiteSpace(decorationID))
        {
            Debug.LogError("Empty Slot, Source Image, Decoration ID를 확인하세요.", this);
            icon.enabled = false;
            enabled = false;
            return;
        }
        Refresh();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (slots == null || simulated == null) return;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null || !Keyboard.current.pKey.wasPressedThisFrame) return;
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (!Input.GetKeyDown(KeyCode.P)) return;
#else
        return;
#endif
        GrantNext();
    }

    void GrantNext()
    {
        foreach (var slot in slots)
        {
            if (!slot || !slot.enabled || slot.State() != EDecorationState.NotAcquired ||
                !simulated.AcquireDecoration(slot.decorationID)) continue;
            slot.Refresh();
            break;
        }
    }
#endif

    void Refresh()
    {
        var state = State();
        bool available = state == EDecorationState.Acquired;
        icon.sprite = available ? emptySlot : paw;
        icon.preserveAspect = true;
        icon.raycastTarget = available;
        icon.enabled = state != EDecorationState.NotAcquired;
        if (!statusText) return;
        int collected = data?.GetAcquiredDecorationCount() ?? 0;
        int placed = data?.GetEquippedDecorationCount() ?? 0;
        if (simulated != null)
        {
            collected = placed = 0;
            foreach (var item in rootSlot.slots)
            {
                if (!item) continue;
                var current = item.State();
                if (current != EDecorationState.NotAcquired) collected++;
                if (current == EDecorationState.Equipped) placed++;
            }
        }
        statusText.text = $"Ornaments\nCollected: {collected}/{totalOrnaments}\nPlaced: {placed}/{totalOrnaments}\nUnplaced: {collected - placed}";
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left || State() != EDecorationState.Acquired) return;
        if (data == null || data.GetDecorationState(decorationID) != EDecorationState.Acquired)
        {
            if (simulated != null && simulated.EquipDecoration(decorationID)) Refresh();
            return;
        }
        if (!data.EquipDecoration(decorationID)) return;
        Refresh();
        if (owner && owner.CurrentSaveData == data && owner.CurrentSlot > 0)
        {
            if (!owner.SaveGame()) Debug.LogError("장식 배치 저장 실패. 이번 플레이에만 반영됐습니다.", this);
        }
        else Debug.LogWarning("활성 저장 슬롯이 없어 이번 플레이에만 장식을 유지합니다.", this);
        onPlaced?.Invoke();
    }

#if UNITY_EDITOR
    [ContextMenu("Create 10 Ornament Slots")]
    void CreateSlots()
    {
        if (Application.isPlaying || firstSlot || !gameObject.scene.IsValid() ||
            !transform.parent || !emptySlot || !GetComponent<Image>().sprite ||
            decorationID != "Ornament_01_paw")
        {
            Debug.LogWarning("로비 편집 모드에서 기존 Ornament_01의 이미지와 ID를 확인하세요.", this);
            return;
        }

        Vector2[] positions = {
            new Vector2(-145,-295), new Vector2(0,-210), new Vector2(180,-130),
            new Vector2(-175,-105), new Vector2(50,-35), new Vector2(-90,60),
            new Vector2(102,135), new Vector2(-38,210), new Vector2(0,315)
        };
        var undo = UnityEditor.Undo.GetCurrentGroup();
        UnityEditor.Undo.SetCurrentGroupName("Create ornament slots");
        for (int i = 0; i < positions.Length; i++)
        {
            string id = $"Ornament_{i + 2:00}";
            if (transform.parent.Find(id)) continue;
            var go = new GameObject(id, typeof(RectTransform), typeof(Image), typeof(TreeOrnamentSlot));
            UnityEditor.Undo.RegisterCreatedObjectUndo(go, "Add ornament");
            UnityEditor.Undo.SetTransformParent(go.transform, transform.parent, "Parent ornament");
            go.layer = gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
            rt.sizeDelta = ((RectTransform)transform).sizeDelta;
            rt.anchoredPosition3D = positions[i];
            var img = go.GetComponent<Image>();
            img.sprite = GetComponent<Image>().sprite;
            img.preserveAspect = true;
            var slot = go.GetComponent<TreeOrnamentSlot>();
            slot.firstSlot = this;
            slot.decorationID = id;
            slot.emptySlot = emptySlot;
            slot.statusText = statusText;
            UnityEditor.EditorUtility.SetDirty(slot);
        }
        UnityEditor.Undo.CollapseUndoOperations(undo);
    }
#endif
}