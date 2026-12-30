using SharpAstrology.Enums;

namespace SharpAstrology.BlazorComponents;

/// <summary>
/// The colors of a <see cref="VedicChart"/>, whichever type it is drawn in.
/// </summary>
public sealed class VedicChartStyleOptions
{
    /// <summary>
    /// The color of the pale sign symbol in the background of a field.
    /// The defaults follow the elements, fire is red, earth is green, air is dark goldenrod and water is blue.
    /// </summary>
    public Dictionary<Zodiac, string> SignColorMap { get; set; } = new()
    {
        [Zodiac.Aries] = "red",
        [Zodiac.Taurus] = "green",
        [Zodiac.Gemini] = "darkgoldenrod",
        [Zodiac.Cancer] = "blue",
        [Zodiac.Leo] = "red",
        [Zodiac.Virgo] = "green",
        [Zodiac.Libra] = "darkgoldenrod",
        [Zodiac.Scorpio] = "blue",
        [Zodiac.Sagittarius] = "red",
        [Zodiac.Capricorn] = "green",
        [Zodiac.Aquarius] = "darkgoldenrod",
        [Zodiac.Pisces] = "blue"
    };

    /// <summary>
    /// The opacity of the sign symbol in the background of a field.
    /// </summary>
    public string SignSymbolOpacity { get; set; } = "0.2";

    /// <summary>
    /// The color of the planets of the chart.
    /// </summary>
    public string ColorPlanets { get; set; } = "black";

    /// <summary>
    /// The color of the planets of the comparator chart. The default is the one of the western charts
    /// in SharpAstrology.West.BlazorComponents.
    /// </summary>
    public string ColorComparatorPlanets { get; set; } = "#ff4081";

    /// <summary>
    /// The color of the grid lines and of the ascendant marker.
    /// </summary>
    public string ColorGrid { get; set; } = "black";

    /// <summary>
    /// The color of the degrees and of the numbers in the fields.
    /// </summary>
    public string ColorText { get; set; } = "black";

    /// <summary>
    /// The color a planet takes while the pointer rests on it.
    /// </summary>
    public string HoverColorPlanets { get; set; } = "red";
}
