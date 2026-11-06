/// <summary>
/// The four things a stray cat can be doing. A cat is in exactly one state at a time,
/// and Cat.Tick runs a different method for each.
/// </summary>
public enum CatState
{
    // Strolling between random points in the play area.
    Wander,

    // Creeping toward the laser dot and waiting next to it.
    Stalk,

    // Leaping onto the dot after a click.
    Pounce,

    // Rescued: trotting off the edge of the play area, then destroyed.
    Leave
}
