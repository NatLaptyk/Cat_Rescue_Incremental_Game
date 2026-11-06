/// <summary>
/// What an upgrade multiplies. An enum is a fixed list of named choices;
/// the Inspector shows a field of this type as a dropdown.
/// </summary>
public enum UpgradeEffect
{
    // Multiplies the cats rescued per click.
    ClickMultiplier,

    // Multiplies one helper's production. The definition says which helper in TargetHelper.
    HelperMultiplier,

    // Multiplies everything: clicks and every helper.
    GlobalMultiplier
}
