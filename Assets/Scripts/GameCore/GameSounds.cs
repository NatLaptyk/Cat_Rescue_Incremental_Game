using UnityEngine;

/// <summary>
/// Plays the game's sounds: a click for every laser click, a meow when cats pounce, bubbles when a cat
/// bursts into hearts, and a purr when the player buys something in the shop.
/// It only listens to events, so the laser, the cats and the shop know nothing about sound.
/// </summary>
public class GameSounds : MonoBehaviour
{
    #region Serialized Fields

    [Header("Who to listen to")]
    // The laser tells us about every click, and about clicks that made cats pounce.
    [SerializeField] private LaserPointer _laser;

    // The spawner tells us when one of its cats bursts into hearts.
    [SerializeField] private CatSpawner _catSpawner;

    // The catcher tells us when the golden cat is caught.
    [SerializeField] private GoldenCatCatcher _goldenCatCatcher;

    // The helper shop tells us when a helper is bought.
    [SerializeField] private HelperManager _helperManager;

    // The upgrade shop tells us when an upgrade is bought.
    [SerializeField] private UpgradeManager _upgradeManager;

    [Header("Click")]
    // The speaker the click comes out of.
    [SerializeField] private AudioSource _clickSource;

    // The click recording.
    [SerializeField] private AudioClip _clickClip;

    // How loud the click is, from 0 (silent) to 1 (full). Range draws a slider in the Inspector.
    [SerializeField, Range(0f, 1f)] private float _clickVolume = 1f;

    // Every click is played a little lower or higher: a random pitch between x and y. 1 is the recording as it is.
    [SerializeField] private Vector2 _clickPitch = new Vector2(0.95f, 1.05f);

    [Header("Meow")]
    // The speaker the meows come out of.
    [SerializeField] private AudioSource _meowSource;

    // One or more meow recordings. A random one is picked every time.
    [SerializeField] private AudioClip[] _meowClips;

    // How loud a meow is, from 0 (silent) to 1 (full).
    [SerializeField, Range(0f, 1f)] private float _meowVolume = 0.6f;

    // The random pitch of a meow, between x and y. One recording sounds like many cats.
    [SerializeField] private Vector2 _meowPitch = new Vector2(0.9f, 1.15f);

    // The shortest time between two meows, in seconds, so fast clicking does not turn into one long noise.
    [SerializeField] private float _meowGap = 0.15f;

    [Header("Bubbles")]
    // The speaker the bubbles come out of.
    [SerializeField] private AudioSource _bubbleSource;

    // The bubble recording, played when a cat bursts into hearts.
    [SerializeField] private AudioClip _bubbleClip;

    // How loud the bubbles are, from 0 (silent) to 1 (full).
    [SerializeField, Range(0f, 1f)] private float _bubbleVolume = 0.3f;

    // The random pitch of the bubbles, between x and y.
    [SerializeField] private Vector2 _bubblePitch = new Vector2(0.9f, 1.2f);

    // The shortest time between two bubble sounds, in seconds. Cats that burst together share one sound.
    [SerializeField] private float _bubbleGap = 0.05f;

    [Header("Purr")]
    // The speaker the purr comes out of.
    [SerializeField] private AudioSource _purrSource;

    // The purr recording. It is played in a loop, so a recording of any length works.
    [SerializeField] private AudioClip _purrClip;

    // How loud the purr is at its loudest, from 0 (silent) to 1 (full).
    [SerializeField, Range(0f, 1f)] private float _purrVolume = 1f;

    // How long the purr goes on after a purchase, in seconds. Buying again starts the count again.
    [SerializeField] private float _purrSeconds = 1.5f;

    // How long the purr takes to fade in, and to fade out, in seconds.
    [SerializeField] private float _purrFadeSeconds = 0.3f;

    #endregion

    #region Private Fields

    // The moment the next meow is allowed, on the game's clock (Time.time).
    private float _nextMeowTime;

    // The moment the next bubble sound is allowed, on the game's clock.
    private float _nextBubbleTime;

    // True from the first purchase until the purr has faded out completely.
    private bool _isPurring;

    // Seconds of purring left. At 0 the purr starts to fade out.
    private float _purrTimeLeft;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Starts listening to the laser, the cats and both shops.
    /// </summary>
    /// <summary>
    /// Unity calls OnEnable when the object is switched on. It only delegates.
    /// </summary>
    private void OnEnable()
    {
        StartListening();
    }

    /// <summary>
    /// Unity calls OnDisable when the object is switched off. It only delegates.
    /// </summary>
    private void OnDisable()
    {
        StopListening();
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates.
    /// </summary>
    private void Update()
    {
        TickPurr();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Called by the laser's Clicked event on every click in the play area. The two values are not needed here.
    /// </summary>
    /// <param name="position">Where the dot was when the player clicked.</param>
    /// <param name="loveGained">How much Love the click paid out.</param>
    private void OnClicked(Vector3 position, double loveGained)
    {
        PlayOnce(_clickSource, _clickClip, _clickVolume, _clickPitch);
    }

    /// <summary>
    /// Called by the laser's Pounced event, once per click that made at least one cat leap.
    /// </summary>
    /// <param name="cats">How many cats leapt. One meow is enough for all of them.</param>
    private void OnPounced(int cats)
    {
        PlayMeow();
    }

    /// <summary>
    /// Called when a stray bursts into hearts (the spawner's CatRescued) or the golden cat is caught (Caught).
    /// </summary>
    private void OnHeartBurst()
    {
        PlayBubbles();
    }

    /// <summary>
    /// Called by the Bought event of either shop.
    /// </summary>
    private void OnBought()
    {
        StartPurr();
    }

    /// <summary>
    /// Plays one random meow, unless the last meow started a moment ago.
    /// </summary>
    private void PlayMeow()
    {
        // Guard: no meow recordings in the list.
        if (_meowClips == null || _meowClips.Length == 0)
        {
            return;
        }

        // Guard: the last meow started less than _meowGap seconds ago.
        if (Time.time < _nextMeowTime)
        {
            return;
        }

        // Random.Range with whole numbers never returns the second number, so this is always a valid position in the list.
        AudioClip clip = _meowClips[Random.Range(0, _meowClips.Length)];

        PlayOnce(_meowSource, clip, _meowVolume, _meowPitch);

        _nextMeowTime = Time.time + _meowGap;
    }

    /// <summary>
    /// Plays the bubbles, unless they started a moment ago. Four cats bursting in the same frame make one sound.
    /// </summary>
    private void PlayBubbles()
    {
        // Guard: the last bubble sound started less than _bubbleGap seconds ago.
        if (Time.time < _nextBubbleTime)
        {
            return;
        }

        PlayOnce(_bubbleSource, _bubbleClip, _bubbleVolume, _bubblePitch);

        _nextBubbleTime = Time.time + _bubbleGap;
    }

    /// <summary>
    /// Plays a recording once through a speaker, at a random pitch.
    /// </summary>
    /// <param name="source">The speaker to play through.</param>
    /// <param name="clip">The recording to play.</param>
    /// <param name="volume">How loud, from 0 to 1.</param>
    /// <param name="pitch">The pitch is picked at random between x and y.</param>
    private void PlayOnce(AudioSource source, AudioClip clip, float volume, Vector2 pitch)
    {
        // Guard: no recording in the slot. That sound simply stays silent.
        if (clip == null)
        {
            return;
        }

        // Pitch is speed: above 1 plays faster and higher, below 1 slower and lower.
        // It belongs to the speaker, which is why every kind of sound has a speaker of its own.
        source.pitch = Random.Range(pitch.x, pitch.y);

        // PlayOneShot plays a recording once, on top of anything this speaker is already playing.
        source.PlayOneShot(clip, volume);
    }

    /// <summary>
    /// Starts the purr, or keeps it going if it is already playing.
    /// </summary>
    private void StartPurr()
    {
        // Guard: no purr recording assigned.
        if (_purrClip == null)
        {
            return;
        }

        // Every purchase starts the count again: five quick purchases are one long purr, not five purrs on top of each other.
        _purrTimeLeft = _purrSeconds;

        // Guard: already purring. The fresh count is all it needed.
        if (_isPurring)
        {
            return;
        }

        _purrSource.clip = _purrClip;

        // loop: when the recording ends, start it again from the beginning.
        _purrSource.loop = true;

        // Start silent. TickPurr turns the volume up a little every frame.
        _purrSource.volume = 0f;
        _purrSource.Play();

        _isPurring = true;
    }

    /// <summary>
    /// Runs every frame: fades the purr in while there is time left, fades it out after, and stops it once it is silent.
    /// </summary>
    private void TickPurr()
    {
        // Guard: no purr is playing.
        if (!_isPurring)
        {
            return;
        }

        _purrTimeLeft -= Time.deltaTime;

        // Where the volume is heading: full while there is time left, silent after.
        float targetVolume = 0f;

        if (_purrTimeLeft > 0f)
        {
            targetVolume = _purrVolume;
        }

        // Speed in volume per second: the whole way from silent to full takes _purrFadeSeconds.
        // Mathf.Max picks the bigger number, so a fade time of 0 in the Inspector cannot cause a division by zero.
        float fadeSpeed = _purrVolume / Mathf.Max(_purrFadeSeconds, 0.01f);

        // MoveTowards moves a number towards a target by at most the given step, and never past it.
        _purrSource.volume = Mathf.MoveTowards(_purrSource.volume, targetVolume, fadeSpeed * Time.deltaTime);

        // Guard: there is time left, or the fade-out has not finished.
        if (_purrTimeLeft > 0f || _purrSource.volume > 0f)
        {
            return;
        }

        _purrSource.Stop();
        _isPurring = false;
    }
    /// <summary>
    /// Starts listening to the laser, the cats and both shops. A slot that is empty in the Inspector is skipped,
    /// so a test scene with only a laser, or only a shop, plays the sounds it can and stays silent for the rest.
    /// </summary>
    private void StartListening()
    {
        // Each "if" guards one slot. "!= null" is true when something has been dragged into the slot.
        if (_laser != null)
        {
            _laser.Clicked += OnClicked;
            _laser.Pounced += OnPounced;
        }

        if (_catSpawner != null)
        {
            _catSpawner.CatRescued += OnHeartBurst;
        }

        if (_goldenCatCatcher != null)
        {
            _goldenCatCatcher.Caught += OnHeartBurst;
        }

        if (_helperManager != null)
        {
            _helperManager.Bought += OnBought;
        }

        if (_upgradeManager != null)
        {
            _upgradeManager.Bought += OnBought;
        }
    }

    /// <summary>
    /// Stops listening, so a disabled GameSounds is never called. The same guards, with "-=" in place of "+=".
    /// </summary>
    private void StopListening()
    {
        if (_laser != null)
        {
            _laser.Clicked -= OnClicked;
            _laser.Pounced -= OnPounced;
        }

        if (_catSpawner != null)
        {
            _catSpawner.CatRescued -= OnHeartBurst;
        }

        if (_goldenCatCatcher != null)
        {
            _goldenCatCatcher.Caught -= OnHeartBurst;
        }

        if (_helperManager != null)
        {
            _helperManager.Bought -= OnBought;
        }

        if (_upgradeManager != null)
        {
            _upgradeManager.Bought -= OnBought;
        }
    }

    #endregion
}
