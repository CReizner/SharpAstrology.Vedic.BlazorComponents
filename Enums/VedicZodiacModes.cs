namespace SharpAstrology.BlazorComponents;

/// <summary>
/// Determines which zodiac a chart is drawn against.
/// </summary>
public enum VedicZodiacModes
{
    /// <summary>
    /// The longitudes of the chart are taken as they are.
    /// Use this if the ephemerides already calculated sidereally.
    /// </summary>
    Signs,

    /// <summary>
    /// The ayanamsa of the chart is subtracted from every longitude.
    /// Use this if the chart was calculated tropically.
    /// </summary>
    Constellations
}
