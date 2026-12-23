using UnityEngine;

[RequireComponent(typeof(CDogPlayground))]
public class CDogPlaygroundOrbit : MonoBehaviour
{
    [SerializeField] private Transform _center;
    [SerializeField] private SpriteRenderer _kongE;
    [SerializeField] private SpriteRenderer _rangE;
    [SerializeField] private Vector2 _radius = new Vector2(4.1f, 1.35f);
    [SerializeField, Min(0f)] private float _degreesPerSecond = 100f;
    [SerializeField, Min(0f)] private float _bounceHeight = 0.12f;

    private CDogPlayground _game;
    private Animator _kongAnimator;
    private Animator _rangAnimator;
    private float _angle;
    private float _elapsed;

    private void Awake()
    {
        _game = GetComponent<CDogPlayground>();
        if (_kongE != null)
            _kongAnimator = _kongE.GetComponent<Animator>();
        if (_rangE != null)
            _rangAnimator = _rangE.GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _angle = 0f;
        _elapsed = 0f;
        PlaceDogs();
        SetRunAnimationSpeed(0f);
    }

    private void LateUpdate()
    {
        bool isPlaying = _game != null && _game.Condition == EGameCondition.Playing;
        SetRunAnimationSpeed(isPlaying ? 1f : 0f);
        if (!isPlaying)
            return;

        _elapsed += Time.deltaTime;
        _angle = Mathf.Repeat(_angle + _degreesPerSecond * Time.deltaTime, 360f);
        PlaceDogs();
    }

    private void SetRunAnimationSpeed(float speed)
    {
        if (_kongAnimator != null)
            _kongAnimator.speed = speed;
        if (_rangAnimator != null)
            _rangAnimator.speed = speed;
    }

    private void PlaceDogs()
    {
        if (_center == null)
            return;

        PlaceDog(_kongE, _angle, 0f);
        PlaceDog(_rangE, _angle + 180f, Mathf.PI * 0.5f);
    }

    private void PlaceDog(SpriteRenderer dog, float angle, float bouncePhase)
    {
        if (dog == null)
            return;

        float radians = angle * Mathf.Deg2Rad;
        float depth = Mathf.Sin(radians);
        float bounce = Mathf.Abs(Mathf.Sin(_elapsed * 14f + bouncePhase)) * _bounceHeight;
        dog.transform.localPosition = _center.localPosition
            + new Vector3(Mathf.Cos(radians) * _radius.x, depth * _radius.y + bounce, 0f);
        dog.sortingOrder = depth > 0f ? 1 : 3;

        // Both run sprites face left by default, so flip along the horizontal tangent.
        dog.flipX = depth < 0f;
    }
}
