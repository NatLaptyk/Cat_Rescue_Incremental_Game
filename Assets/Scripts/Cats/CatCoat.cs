using UnityEngine;

/// <summary>
/// One cat colour: every pose and animation the Cat script can show. One asset per coat,
/// so adding a coat is a new asset and some dragging, not code.
/// Every entry is a list of pictures: a list of one is a still pose, a longer list is an animation.
/// </summary>
[CreateAssetMenu(fileName = "Coat_New", menuName = "Cat Rescue/Cat Coat")]
public class CatCoat : ScriptableObject
{
    #region Serialized Fields

    [Header("Moving")]
    // The walk cycle: the two pictures of the Walk sheet.
    [SerializeField] private Sprite[] _walk;

    // Creeping low toward the laser dot, and landing after a leap: the third picture of the Pounce sheet.
    [SerializeField] private Sprite[] _creep;

    // In the air during a pounce: the second picture of the Pounce sheet.
    [SerializeField] private Sprite[] _leap;

    [Header("Resting")]
    // Standing still: the standing picture at the right of the Idle sheet.
    [SerializeField] private Sprite[] _stand;

    // Sitting: the first picture of the Pounce sheet.
    [SerializeField] private Sprite[] _sit;

    // Lying down: the fourth picture of the Pounce sheet.
    [SerializeField] private Sprite[] _lie;

    // Crouched with the tail swishing: the four crouched pictures of the Idle sheet, from tail lowest to tail highest.
    [SerializeField] private Sprite[] _tailSwish;

    #endregion

    #region Properties

    // The walk cycle.
    public Sprite[] Walk => _walk;

    // Creeping, and landing.
    public Sprite[] Creep => _creep;

    // Leaping.
    public Sprite[] Leap => _leap;

    // Standing still.
    public Sprite[] Stand => _stand;

    // Sitting.
    public Sprite[] Sit => _sit;

    // Lying down.
    public Sprite[] Lie => _lie;

    // Crouched, tail swishing.
    public Sprite[] TailSwish => _tailSwish;

    #endregion
}