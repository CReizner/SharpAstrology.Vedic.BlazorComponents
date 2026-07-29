namespace SharpAstrology.BlazorComponents;

/// <summary>
/// Determines how a chart labels its boxes with house numbers.
/// </summary>
public enum VedicHouseNumberings
{
    /// <summary>
    /// Every house cusp is drawn in the box its longitude falls into. A box can carry
    /// several numbers or none. Use this for a chart with a house system that does not
    /// follow the sign boundaries, like Placidus.
    /// </summary>
    FromCusps,

    /// <summary>
    /// The boxes are counted from the box of the ascendant, so every box carries exactly
    /// one number. The house cusps of the chart are not read.
    ///
    /// Use this for a rashi chart. A whole sign house is defined over sign boundaries, and
    /// a cusp calculated in the tropical zodiac is no boundary in the sidereal one. With
    /// <see cref="FromCusps"/> the twelve numbers would then sit one box off.
    /// </summary>
    WholeSignFromAscendant
}
