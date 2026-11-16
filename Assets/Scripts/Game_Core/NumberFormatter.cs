using System.Globalization;
/// <summary>
/// Turns big numbers into short text for the screen: 999, 1.23K, 45.6M, 7.8T.
/// After K, M, B and T come Qa, Qi, Sx, Sp, Oc, No and Dc; anything bigger is shown in scientific notation.
/// It keeps up to three significant digits and cuts the rest off instead of rounding,
/// so the player never sees more Love than they really have.
/// It is a static class: nothing is created, other scripts call NumberFormatter.Format directly.
/// </summary>
public static class NumberFormatter
{
    #region Fields

    // The short name for each group of three zeros.
    // Index 0 is "no suffix" (under 1,000), 
    // index 1 is thousands (K), index 2 is millions (M), and so on.
    private static readonly string [] _suffixes =
    { 
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    // A tiny amount we add before cutting off decimals.
    // A double sometimes stores 2.3 as 2.2999999999, and without this nudge
    // we would show "2.2" instead of "2.3".
    // e means “times 10 to the power of”
    private const double FloatingPointNudge = 1e-9;

    #endregion

    #region Public Methods

/// <summary>
/// Turns any number into display text. Numbers under 1,000 are shown as they are;
/// bigger ones are divided down and given a suffix.
/// </summary>
/// <param name="value">The number to show.</param>
/// <param name="decimalsUnderThousand">How many decimals to keep below 1,000. Usually 0.</param>
/// <returns>The text to put on screen, for example "45.6M".</returns>
    public static string Format(double value, int decimalsUnderThousand = 0)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return "???";
        }

        if(value <0)
        {
            return "-" + Format(-value, decimalsUnderThousand);
        }

        if (value < 1000)
        {
            return FormatUnderThousand(value, decimalsUnderThousand);
        }

        return FormatWithSuffix(value);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Formats a number below 1,000 with a fixed number of decimals and no suffix.
    /// </summary>
    /// <param name="value">A number from 0 up to (not including) 1,000.</param>
    /// <param name="decimals">How many decimals to keep.</param>
    /// <returns>Text such as "15" or "0.1".</returns>
    private static string FormatUnderThousand(double value, int decimals)
    {
       // Cut off the extra decimals (never round up).
       double cut = Truncate (value, decimals);

       // "F0" means "fixed-point with 0 decimals", "F1" means 1 decimal, and so on.
       // InvariantCulture makes sure the decimal mark is always a dot, even on a French PC.
       return cut.ToString ("F" + decimals, CultureInfo.InvariantCulture);
       
    }

    /// <summary>
    /// Formats a number of 1,000 or more as three significant digits plus a suffix.
    /// </summary>
    /// <param name="value">A number of at least 1,000.</param>
    /// <returns>Text such as "1.23K", "45.6M" or, past the last suffix, "1.23e36".</returns>
    private static string FormatWithSuffix (double value)
    {
        // Divide by 1,000 until the number is under 1,000.
        // Each division moves one step along the suffix list.
        int tier = 0;
        double scaled = value;
        while (scaled >= 1000 && tier < _suffixes.Length - 1)
        {
            scaled /=1000;
            tier++;
                        
        }

        // Still 1,000 or more: we ran out of suffixes, so use scientific notation like "1.23e36".
        if (scaled >=1000)
        {
            return value.ToString ("0.##e0", CultureInfo.InvariantCulture);
        }

        // Keep three significant digits: 1.23, 12.3 or 123.
        int decimals = 2;
        if (scaled>=100)
        {
            decimals = 0;
        }
        else if (scaled>=10)
        {
            decimals = 1;
        }

        // "#" is a decimal place that only shows when it isn't a trailing zero.
    // "0.##" turns 2.50 into "2.5" and 1.00 into "1"; "F2" would keep both zeros.
    string pattern = "0";
    if (decimals == 2)
    {
        pattern = "0.##";
    }
    else if (decimals == 1)
    {
        pattern = "0.#";
    }

string number = Truncate(scaled, decimals).ToString(pattern, CultureInfo.InvariantCulture);
        return number + _suffixes[tier];
    }

    /// <summary>
    /// Cuts a number down to a number of decimals without rounding up.
    /// </summary>
    /// <param name="value">The number to cut.</param>
    /// <param name="decimals">How many decimals to keep.</param>
    /// <returns>The number with the extra decimals removed, for example 1.239 to 2 decimals is 1.23.</returns>
    private static double Truncate (double value, int decimals)
    {
        // Example with 2 decimals: 1.239 × 100 = 123.9, floor = 123, ÷ 100 = 1.23.
        double factor = System.Math.Pow (10, decimals);
        return System.Math.Floor (value*factor + FloatingPointNudge) / factor;
    }

    #endregion
}
