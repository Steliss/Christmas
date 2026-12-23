using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class MiniGameHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text chapterText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image[] hearts = new Image[3];
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Image gaugeFill;
    [SerializeField] private TMP_Text goalPercentText;
    [SerializeField] private TMP_Text guideText;
    [SerializeField] private TMP_Text keyText;


    private void Reset()
    {
        chapterText = FindChild<TMP_Text>("ChapterText");
        timerText = FindChild<TMP_Text>("TimerText");
        hearts = new Image[3];
        for (int i = 0; i < hearts.Length; i++)
            hearts[i] = FindChild<Image>($"Heart_{i + 1:00}");

        if (hearts[0] != null)
            fullHeart = hearts[0].sprite;

        gaugeFill = FindChild<Image>("GaugeFill");
        goalPercentText = FindChild<TMP_Text>("GoalPercentText");
        guideText = FindChild<TMP_Text>("GuideText");
        keyText = FindChild<TMP_Text>("KeyText");
    }

    private T FindChild<T>(string childName) where T : Component
    {
        foreach (T child in GetComponentsInChildren<T>(true))
            if (child.name == childName)
                return child;

        return null;
    }

    public bool IsConfigured()
    {
        if (!chapterText || !timerText || !fullHeart || !emptyHeart || !gaugeFill || !goalPercentText || !guideText || !keyText || hearts == null || hearts.Length == 0)
            return false;

        foreach (Image heart in hearts)
            if (!heart)
                return false;

        return true;
    }

    public void SetChapter(int number, string title)
    {
        string heading = number == CFreeModeSession.AllGamesStageID
            ? "Free Mode"
            : CFreeModeSession.IsActive ? $"Free Mode · Chapter {number:00}" : $"Chapter {number:00}";
        chapterText.text = $"<size=26><b>{heading}</b></size>\n<size=40><b>{title}</b></size>";
    }

    public void SetLives(int remaining, int maximum)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(i < maximum);
            hearts[i].sprite = i < remaining ? fullHeart : emptyHeart;
        }
    }

    public void SetTime(float seconds)
    {
        int time = Mathf.Max(0, Mathf.CeilToInt(seconds));
        timerText.text = $"{time / 60:00}:{time % 60:00}";
    }

    public void SetProgress(float fraction)
    {
        float value = Mathf.Clamp01(fraction);
        gaugeFill.fillAmount = value;
        goalPercentText.text = $"{Mathf.RoundToInt(value * 100f)}%";
    }

    public void SetGuide(string instruction, string key)
    {
        guideText.text = instruction;
        keyText.text = key;
    }
}
