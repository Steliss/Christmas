using TMPro;
using UnityEngine;

internal static class TugLeadGauge
{
    private const float PressLeadAtFullGauge = 8f;

    public static void SetDifference(int difference, RectTransform playerFill, RectTransform computerFill, TMP_Text label)
    {
        float lead = difference / PressLeadAtFullGauge;
        if (playerFill != null)
            playerFill.localScale = new Vector3(Mathf.Clamp01(lead), 1f, 1f);
        if (computerFill != null)
            computerFill.localScale = new Vector3(Mathf.Clamp01(-lead), 1f, 1f);

        if (label == null)
            return;

        if (difference > 0)
            label.SetText("민아 우세 +{0}", difference);
        else if (difference < 0)
            label.SetText("콩이 우세 +{0}", -difference);
        else
            label.SetText("동점");
    }
}
