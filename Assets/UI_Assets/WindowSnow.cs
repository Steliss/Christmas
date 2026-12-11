using UnityEngine;
using UnityEngine.UI;

public class WindowSnow : MonoBehaviour
{
    [SerializeField] private Sprite flakeSprite;
    [SerializeField, Min(1)] private int flakeCount = 30;
    [SerializeField] private Rect snowArea = new Rect(-40f, -220f, 490f, 660f);
    private RectTransform[] flakes;
    private float[] fallSpeeds;
    private float[] driftSpeeds;

    private void Start()
    {
        if (flakeSprite == null)
        {
            enabled = false;
            return;
        }

        flakes = new RectTransform[flakeCount];
        fallSpeeds = new float[flakeCount];
        driftSpeeds = new float[flakeCount];

        for (int i = 0; i < flakes.Length; i++)
        {
            var flake = new GameObject($"Snowflake {i + 1}", typeof(RectTransform));
            flake.transform.SetParent(transform, false);

            var image = flake.AddComponent<Image>();
            image.sprite = flakeSprite;
            image.raycastTarget = false;
            image.color = new Color(1f, 1f, 1f, Random.Range(0.45f, 0.85f));

            flakes[i] = image.rectTransform;
            float size = Random.Range(14f, 38f);
            flakes[i].sizeDelta = new Vector2(size, size);

            fallSpeeds[i] = Random.Range(45f, 105f);
            driftSpeeds[i] = Random.Range(-10f, 10f);
            flakes[i].anchoredPosition = new Vector2(Random.Range(snowArea.xMin, snowArea.xMax),Random.Range(snowArea.yMin, snowArea.yMax));
        }
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        for (int i = 0; i < flakes.Length; i++)
        {
            Vector2 position = flakes[i].anchoredPosition;
            position.x += driftSpeeds[i] * deltaTime;
            position.y -= fallSpeeds[i] * deltaTime;

            if (position.y < snowArea.yMin)
            {
                position.x = Random.Range(snowArea.xMin, snowArea.xMax);
                position.y = snowArea.yMax;
            }

            flakes[i].anchoredPosition = position;
        }
    }
}