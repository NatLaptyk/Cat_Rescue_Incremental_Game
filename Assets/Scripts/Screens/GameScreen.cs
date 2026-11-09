/// <summary>
/// The full screen panels that can be opened via the bottom UI bar.
/// None means no panel: the player sees the neighbourhood = the normal game view.
/// </summary>
public enum GameScreen
{
    // No panel open: the neighbourhood is showing.
    None, 

    // The map of "Montréal".
    CityMap, 

    // The cat tree (prestige upgrades).
    CatTree,

    // The collectible cards.
    CatCards
    
}
