using UnityEngine;

/// <summary>
/// The picture of a cat. It plays a list of sprites as an animation and keeps every picture lined up:
/// feet on the ground and nose the same distance ahead, whichever way the cat faces.
/// It sits on a child of the cat, so it can slide the picture around without moving the cat itself.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class CatBody : MonoBehaviour
{
    #region Serialized Fields

    // How far the cat's nose is ahead of the cat's position, in world units. About half a body length.
    [SerializeField] private float _noseOffset = 0.15f;

    #endregion

    #region Private Fields

    // Draws the picture. Found in Awake.
    private SpriteRenderer _spriteRenderer;

    // The pictures being played, in order. A list of one is a still pose.
    private Sprite[] _frames;

    // Which picture of the list is showing. 0 is the first.
    private int _index;

    // +1 while playing forward through the list, -1 while playing backward.
    private int _step = 1;

    // True: play to the end and back again. False: jump from the last picture back to the first.
    private bool _backAndForth;

    // How long each picture stays up, in seconds.
    private float _secondsPerFrame;

    // Seconds left before the next picture.
    private float _timer;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake as soon as the cat is created, before the Cat script asks for any animation.
    /// </summary>
    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates.
    /// </summary>
    private void Update()
    {
        TickAnimation();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Starts playing a list of pictures. Asking for the list that is already playing only updates the speed,
    /// so the Cat script can safely ask every frame.
    /// </summary>
    /// <param name="frames">The pictures, in order. A list of one is a still pose.</param>
    /// <param name="framesPerSecond">How many pictures to show each second.</param>
    /// <param name="backAndForth">True to play 1, 2, 3, 2, 1... instead of 1, 2, 3, 1, 2, 3...</param>
    public void Play(Sprite[] frames, float framesPerSecond, bool backAndForth)
    {
        // Guard: this coat has no pictures for that animation. Keep showing what is already there.
        if (frames == null || frames.Length == 0)
        {
            return;
        }

        // Mathf.Max picks the bigger number, so a speed of 0 in the Inspector cannot cause a division by zero.
        _secondsPerFrame = 1f / Mathf.Max(framesPerSecond, 0.1f);

        // Guard: already playing this list. Starting over every frame would freeze it on its first picture.
        if (frames == _frames)
        {
            return;
        }

        _frames = frames;
        _backAndForth = backAndForth;
        _index = 0;
        _step = 1;
        _timer = _secondsPerFrame;

        ShowFrame();
    }

    /// <summary>
    /// Turns the cat to face left or right. The pictures are drawn facing right.
    /// </summary>
    /// <param name="left">True to face left.</param>
    public void FaceLeft(bool left)
    {
        // Guard: already facing that way.
        if (_spriteRenderer.flipX == left)
        {
            return;
        }

        // flipX mirrors the picture.
        _spriteRenderer.flipX = left;

        // A mirrored picture has to be lined up again.
        ShowFrame();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Counts down to the next picture.
    /// </summary>
    private void TickAnimation()
    {
        // Guard: nothing is playing yet, or it is a still pose.
        if (_frames == null || _frames.Length < 2)
        {
            return;
        }

        _timer -= Time.deltaTime;

        if (_timer > 0f)
        {
            return;
        }

        _timer += _secondsPerFrame;
        NextFrame();
    }

    /// <summary>
    /// Moves on to the next picture in the list.
    /// </summary>
    private void NextFrame()
    {
        _index += _step;

        if (_backAndForth)
        {
            // At the last or the first picture, turn around: 0, 1, 2, 3, 2, 1, 0, 1...
            if (_index >= _frames.Length - 1 || _index <= 0)
            {
                _step = -_step;
            }
        }
        else if (_index >= _frames.Length)
        {
            // Past the last picture: start again from the first: 0, 1, 2, 0, 1, 2...
            _index = 0;
        }

        ShowFrame();
    }

    /// <summary>
    /// Shows the current picture and slides this object so the picture is lined up with the cat.
    /// </summary>
    private void ShowFrame()
    {
        // Guard: FaceLeft can be called before anything is playing.
        if (_frames == null)
        {
            return;
        }

        Sprite frame = _frames[_index];

        // Guard: an empty slot in the coat's list. Keep the picture that is already showing.
        if (frame == null)
        {
            return;
        }

        _spriteRenderer.sprite = frame;

        // bounds is the picture's rectangle measured from its pivot: min is its bottom-left corner, max its top-right.
        Bounds bounds = frame.bounds;

        // Up: lift the picture until its bottom edge sits on the cat's position, which is the ground under the cat.
        float up = -bounds.min.y;

        // Sideways: slide the picture until its right edge (the nose) is the nose offset ahead of the cat's position.
        float sideways = _noseOffset - bounds.max.x;

        // A mirrored picture has its nose on the left, so it needs the mirrored slide.
        if (_spriteRenderer.flipX)
        {
            sideways = -sideways;
        }

        // localPosition is the position measured from the parent, here the cat.
        transform.localPosition = new Vector3(sideways, up, 0f);
    }

    #endregion
}