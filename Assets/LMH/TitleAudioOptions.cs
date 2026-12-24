using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class TitleAudioOptions : MonoBehaviour
{
    [SerializeField] Button settingsButton;
    [SerializeField] GameObject panel;
    [SerializeField] Button closeButton;
    Button[] menu;
    bool[] enabledBefore;
    bool open;

    void Awake()
    {
        if (!settingsButton && transform.parent)
            settingsButton = transform.parent.Find("Setting_Button")?.GetComponent<Button>();
        if (!settingsButton || !panel || !closeButton)
        {
            Debug.LogError("TitleSettings를 TitleCanvas 바로 아래에 두고 Setting_Button을 확인하세요.", this);
            enabled = false;
            return;
        }
        panel.SetActive(false);
        menu = settingsButton.transform.parent.GetComponentsInChildren<Button>(true);
        enabledBefore = new bool[menu.Length];
    }

    void OnEnable()
    {
        settingsButton.onClick.AddListener(Open);
        closeButton.onClick.AddListener(Close);
    }

    void Open()
    {
        if (open) return;
        open = true;
        for (int i=0; i<menu.Length; i++)
        {
            var button = menu[i];
            if (!button || button.transform.IsChildOf(transform)) continue;
            enabledBefore[i] = button.interactable;
            button.interactable = false;
        }
        transform.SetAsLastSibling();
        panel.SetActive(true);
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(closeButton.gameObject);
    }

    void Close()
    {
        if (!open) return;
        open = false;
        panel.SetActive(false);
        for (int i=0; i<menu.Length; i++)
        {
            var button = menu[i];
            if (button && !button.transform.IsChildOf(transform)) button.interactable = enabledBefore[i];
        }
        if (EventSystem.current && settingsButton && settingsButton.isActiveAndEnabled)
            EventSystem.current.SetSelectedGameObject(settingsButton.gameObject);
    }

    void Update()
    {
        if (open && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }

    void OnDisable()
    {
        if (settingsButton) settingsButton.onClick.RemoveListener(Open);
        if (closeButton) closeButton.onClick.RemoveListener(Close);
        if (open && panel) Close();
    }
}
