using UnityEngine;

/// <summary>
/// The data for one collectible cat card: the cat's name and the card's picture.
/// One asset per card, like HelperDefinition and UpgradeDefinition, so a new card is a new asset and no code.
/// </summary>
[CreateAssetMenu(fileName = "Card_New", menuName = "Cat Rescue/Cat Card")]
public class CatCard : ScriptableObject
{
    #region Serialized Fields

    // The name of the cat on the card, shown when the card pops up.
    [SerializeField] private string _catName = "Ozzy";

    // The picture of the whole card.
    [SerializeField] private Sprite _picture;

    #endregion

    #region Properties

    // The name of the cat on the card.
    public string CatName => _catName;

    // The picture of the whole card.
    public Sprite Picture => _picture;

    #endregion
}