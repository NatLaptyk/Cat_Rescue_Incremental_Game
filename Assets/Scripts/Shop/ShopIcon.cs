using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Everything the icons on the icon bar have in common: the picture, the button, the dimming,
/// the click and the tooltip. HelperIcon and UpgradeIcon both inherit from this class.
/// "abstract" means the class is unfinished on purpose, so it cannot be put on an object by itself.
/// It leaves five gaps, also marked "abstract", and every subclass must fill in all five
/// (To fill the tooltip it needs a name, a description and a price.
/// To dim the icon it needs to know whether the player can afford the item.
/// To handle a click it needs to buy something).
/// IPointerEnterHandler and IPointerExitHandler let this script react to the mouse.
/// Unity calls OnPointerEnter when the mouse moves onto the icon, and OnPointerExit when it moves off.
/// </summary>

//Refactor Goal: no new feature.
//HelperIcon and UpgradeIcon stop repeating each other by inheriting from one abstract class,
//ShopIcon, and the ten events are declared with a named delegate type instead of Action.
//The game plays exactly as before.

public abstract class ShopIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    #region Serialized Fields

    //A helper’s price is _helper.NextCost and an upgrade’s is _upgrade.Cost,
    // and ShopIcon knows about neither. So it only states that these five things exist, without saying what they are.

    // The picture. It is also the Button's Target Graphic, so the Button can tint it.
    [SerializeField] private Image _iconImage;

    // The button on this same object.
    [SerializeField] private Button _button;

    #endregion

    #region Private Fields

    //The tooltip box shared by every icon on the bar - given to us by Setup().
    private ShopTooltip _tooltip;

    //True while the mouse is over this icon. 
    private bool _isHovered;

    //True once Setup() has run. Before that the subclass has nothing to sell yet. 
    private bool _isBound;

    #endregion

    #region Abstract Members

    //The five gaps: "abstract" means: no body here, every subclass must write one with "override".
    //"protected" means: this class and its subclasses can see it, no other script can. 

    //The name at the top of the tooltip.
    protected abstract string Title { get; }

    //The line under the name that says what the item does.
    protected abstract string Description { get; }

    //WHat the item costs righty now in Love currency. 
    protected abstract double Price { get; }

    ///<summary>
    ///Whether the player has enough Love for his item right now.
    ///</summary>
    ///<returns> True when the item can be paid for.</returns>
    protected abstract bool CanAfford();

    ///<summary>
    ///Tries to buy the item. 
    ///The manager behind the subclass decides whther the purchase goes through.
    ///</summary>
    protected abstract void Buy();

    #endregion

    #region Unity Lifecycle

    // The three methods below are "protected virtual" instead of "private".
    // Virtual methods in Unity allow functions in inherited classes to be overridden.
    // "virtual" means a subclass may replace the method with "override" and still run this one with "base.".
    // If they were private and a subclass wrote its own Update, Unity would call only the subclass's Update,
    // and this one would stop running without any error message.

    /// <summary>
    /// Unity calls Update once per frame (not while the icon is hidden). It only delegates.
    /// </summary>
    protected virtual void Update()
    {
        UpdateAffordability();
    }
    /// <summary>
    /// Unity calls OnDisable when the icon is switched off: when the icon bar hides,
    /// or when an upgrade icon hides itself the moment it is bought, with the mouse still on it.
    /// A switched-off icon never gets OnPointerExit, so the tooltip is put away here.
    /// </summary>
    protected virtual void OnDisable()
    {
        HideTooltip();
    }

    /// <summary>
    /// Unity calls OnDestroy when the icon is removed. Stops listening to the click.
    /// </summary>
    protected virtual void OnDestroy()
    {
        _button.onClick.RemoveListener(OnClicked);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Unity's UI calls this when the mouse moves onto the icon.
    /// </summary>
    /// <param name="eventData">Details about the mouse. Not needed here.</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovered = true;
        ShowTooltip();
    }

    /// <summary>
    /// Unity's UI calls this when the mouse moves off the icon.
    /// </summary>
    /// <param name="eventData">Details about the mouse. Not needed here.</param>
    public void OnPointerExit(PointerEventData eventData)
    {
        HideTooltip();
    }

    #endregion

    #region Protected Methods

    /// <summary>
    /// The part of binding that is the same for every icon. Each subclass calls it once, from its own Bind().
    /// </summary>
    /// <param name="icon">The picture to show.</param>
    /// <param name="tooltip">The tooltip box to fill in while the mouse is over this icon.</param>
    protected void Setup(Sprite icon, ShopTooltip tooltip)
    {
        _tooltip = tooltip;
        _iconImage.sprite = icon;

        _button.onClick.AddListener(OnClicked);

        _isBound = true;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Dims the icon when the player cannot afford the item. Polled every frame because Love changes every frame.
    /// </summary>
    private void UpdateAffordability()
    {
        // Guard: the icon is not bound yet.
        if (!_isBound)
        {
            return;
        }

        // A Button that is not interactable shows its Disabled Color and ignores clicks.
        // CanAfford() has no body in this class. C# runs the one written in the subclass this icon really is.
        _button.interactable = CanAfford();
    }

    /// <summary>
    /// Runs when the icon is clicked. This class decides when to buy; the subclass decides what buying means.
    /// </summary>
    private void OnClicked()
    {
        Buy();

        // A helper's next copy costs more than the one just bought. If the tooltip is open, write the new price into it.
        // An upgrade icon hides itself when it is bought; OnDisable has then already set _isHovered to false.
        if (_isHovered)
        {
            ShowTooltip();
        }
    }

    /// <summary>
    /// Fills the tooltip with this item's name, description and price.
    /// </summary>
    private void ShowTooltip()
    {
        // Guard: no tooltip was handed over, or the icon is not bound yet.
        if (_tooltip == null || !_isBound)
        {
            return;
        }

        string price = $"{NumberFormatter.Format(Price)} Love";

        // Every UI picture knows its own rectangle on the screen: rectTransform. The picture is on this same object,
        // so its rectangle is the icon's rectangle.
        _tooltip.Show(_iconImage.rectTransform, Title, Description, price);
    }

    /// <summary>
    /// Puts the tooltip away if it is showing for this icon.
    /// </summary>
    private void HideTooltip()
    {
        _isHovered = false;

        // Guard: no tooltip was handed over. A destroyed object also counts as null in Unity.
        if (_tooltip == null)
        {
            return;
        }

        _tooltip.Hide(_iconImage.rectTransform);
    }

    #endregion
}
