using UnityEngine;

/// <summary>
/// One little heart from a burst. Flies off the way it was launched, falls a little,
/// fades out and removes itself.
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

        // Guard: the heart's time is up (or nobody launched it, so its lifetime is 0). Remove it.
        if (_age >= _lifetime)
        {
            Destroy(gameObject);
            return;
        }

        Move();
        Fade();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Sets the heart going. Called by HeartBurst right after it creates the heart.
    /// </summary>
    /// <param name="sprite">Which of the heart pictures to show.</param>
    /// <param name="velocity">Direction and speed, in world units per second.</param>
    /// <param name="lifetime">How long the heart lives, in seconds.</param>
    public void Launch(Sprite sprite, Vector3 velocity, float lifetime)
    {
        _spriteRenderer.sprite = sprite;
        _velocity = velocity;
        _lifetime = lifetime;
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
    private void Fade()
    {
        // 0 when the heart is new, 1 when its time is up.
        float progress = _age / _lifetime;

        // Color is a struct (a value, like a number), so we cannot change ".a" on the renderer directly.
        // Copy the colour, change the copy, then put the copy back.
        Color colour = _spriteRenderer.color;
        colour.a = 1f - progress;
        _spriteRenderer.color = colour;
    }

    #endregion
}
