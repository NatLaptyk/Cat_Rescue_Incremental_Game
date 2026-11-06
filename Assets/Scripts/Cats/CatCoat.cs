using UnityEngine;

/// <summary>
/// One cat colour: the four poses the Cat script switches between. One asset per coat,
/// so adding a coat is a new asset and four drags, not code. The design doc wants 24 of these.
/// </summary>
[CreateAssetMenu(fileName = "Coat_New", menuName = "Cat Rescue/Cat Coat")]
public class CatCoat : ScriptableObject
{
    #region Serialized Fields

    // Sitting still (the second slice in the sheet).
    [SerializeField] private Sprite _idle;

    // Walking between wander points (the third slice, standing).
    [SerializeField] private Sprite _walk;

    // Creeping toward the dot (the fifth slice, crouched).
    [SerializeField] private Sprite _stalk;

    // Mid-air (the fourth slice).
    [SerializeField] private Sprite _pounce;

    #endregion

    #region Properties

    // Sitting still.
    public Sprite Idle => _idle;

    // Walking.
    public Sprite Walk => _walk;

    // Creeping.
    public Sprite Stalk => _stalk;

    // Leaping.
    public Sprite Pounce => _pounce;

    #endregion
}
