using UnityEngine;

/// < summary >
/// One little heart. Flies off the way it was launched, falls a little and fades out.
/// When its time is up it is not destroyed: it says so with the Finished event,
/// and the HeartPool that made it switches it off and keeps it for the next use.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Heart : MonoBehaviour
{
    #region Serialized Fields

    // How strongly the heart is pulled down: world units per second, every second.
    [SerializeField] private float _gravity = 6f;

    #endregion

    #region Private Fields

    // Draws the heart. Found in Awake.
    private SpriteRenderer _spriteRenderer;

    // How far the heart moves each second, and in which direction.
    private Vector3 _velocity;

    // How long the heart lives, in seconds.
    private float _lifetime;

    // How long the heart has lived so far, in seconds.
    private float _age;

    #endregion

    #region Events

    // The shape of a Finished listener: one parameter, the heart whose time is up.
    public delegate void FinishedEvent(Heart heart);

    // Raised when the heart's time is up. The HeartPool listens and takes the heart back.
    public event FinishedEvent Finished;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake as soon as the heart is created, before Launch is called.
    /// </summary>
    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Unity calls Update once per frame. Ages the heart, moves it and fades it.
    /// </summary>
    private void Update()
    {
        _age += Time.deltaTime;

        // Guard: the heart's time is up (or nobody launched it, so its lifetime is 0).
        if (_age >= _lifetime)
        {
            // "this" is the heart that is running this code. "?." means "only if someone is listening".
            Finished?.Invoke(this);
            return;
        }

        Move();
        Fade();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Sets the heart going. Called by HeartBurst and HeartRain right after they take the heart from the pool.
    /// </summary>
    /// <param name="sprite">Which of the heart pictures to show.</param>
    /// <param name="velocity">Direction and speed, in world units per second.</param>
    /// <param name="lifetime">How long the heart lives, in seconds.</param>
    public void Launch(Sprite sprite, Vector3 velocity, float lifetime)
    {
        _spriteRenderer.sprite = sprite;
        _velocity = velocity;
        _lifetime = lifetime;

        // A heart from the pool has lived before: it is old and see-through. Make it new again.
        _age = 0f;
        SetAlpha(1f);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Moves the heart one frame's worth and lets gravity bend its path downward.
    /// </summary>
    private void Move()
    {
        // Gravity changes the velocity a little every frame: less up, more down.
        _velocity.y -= _gravity * Time.deltaTime;

        // Velocity is "units per second"; times deltaTime gives "units this frame".
        transform.position += _velocity * Time.deltaTime;
    }

    /// <summary>
    /// Makes the heart more see-through the older it gets.
    /// </summary>
    /// <summary>
    /// Makes the heart more see-through the older it gets.
    /// </summary>
    private void Fade()
    {
        // 0 when the heart is new, 1 when its time is up.
        float progress = _age / _lifetime;

        SetAlpha(1f - progress);
    }

    /// <summary>
    /// Sets how solid the heart looks.
    /// </summary>
    /// <param name="alpha">1 is solid, 0 is invisible.</param>
    private void SetAlpha(float alpha)
    {
        // Color is a struct (a value, like a number), so we cannot change ".a" on the renderer directly.
        // Copy the colour, change the copy, then put the copy back.
        Color colour = _spriteRenderer.color;
        colour.a = alpha;
        _spriteRenderer.color = colour;
    }

    #endregion
}
