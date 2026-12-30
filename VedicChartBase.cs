using System.Globalization;
using Microsoft.AspNetCore.Components;
using SharpAstrology.DataModels;
using SharpAstrology.Enums;
using SharpAstrology.Utility;

namespace SharpAstrology.BlazorComponents;

/// <summary>
/// What every vedic drawing has in common.
/// </summary>
/// <remarks>
/// The components have no zodiac of their own. An <see cref="AstrologyChart"/> stands in exactly one
/// zodiac and <see cref="AstrologyChart.CalculationMode"/> says which one, so the longitudes are
/// drawn as they are. A rashi chart needs a chart built with <see cref="EphCalculationMode.Sidereal"/>.
/// </remarks>
public abstract class VedicChartBase : ComponentBase
{
    /// <summary>
    /// The chart to be drawn.
    /// </summary>
    [EditorRequired][Parameter] public AstrologyChart Chart { get; set; } = null!;

    /// <summary>
    /// An optional second chart, for transits or for a second person. <see cref="ShowComparator"/>
    /// has to be set as well.
    /// </summary>
    [Parameter] public AstrologyChart? ComparatorChart { get; set; }

    /// <summary>
    /// Draws the planets of <see cref="ComparatorChart"/> as well. A south indian chart draws them
    /// outside of the boxes and widens the viewBox to make room for them. A north indian chart
    /// draws them into the houses of <see cref="Chart"/>. When the second chart was calculated for a
    /// place, its ascendant stands among its planets.
    /// </summary>
    [Parameter] public bool ShowComparator { get; set; }

    /// <summary>
    /// Draws the degree inside the sign below every planet symbol.
    /// </summary>
    [Parameter] public bool ShowDegrees { get; set; } = true;

    /// <summary>
    /// The colors of the chart.
    /// </summary>
    [Parameter] public VedicChartStyleOptions StyleOptions { get; set; } = new();

    /// <summary>
    /// The width of the chart, written as attribute of the root svg. An empty string is not
    /// allowed, every browser reports it as an error in the console.
    /// </summary>
    [Parameter] public string Width { get; set; } = "100%";

    /// <summary>
    /// The height of the chart, written as attribute of the root svg. An empty string is not
    /// allowed, every browser reports it as an error in the console.
    /// </summary>
    [Parameter] public string Height { get; set; } = "100%";

    /// <summary>
    /// Called with the object that was clicked. A planet hands over a <see cref="Planets"/>, a sign
    /// a <see cref="Zodiac"/> and a house a <see cref="Houses"/>.
    /// </summary>
    [Parameter] public EventCallback<Enum> OnClickCallback { get; set; }

    /// <summary>
    /// Called with the planet of the comparator chart that was clicked. Without it
    /// <see cref="OnClickCallback"/> reports these planets too, and nothing tells the two charts apart.
    /// </summary>
    [Parameter] public EventCallback<Planets> OnComparatorPlanetClick { get; set; }

    protected override void OnParametersSet()
    {
        // Blazor sets the parameters in an arbitrary order and calls this method afterwards,
        // so a check across two parameters belongs here and not in a setter.
        if (Chart is null) throw new InvalidOperationException($"{nameof(Chart)} is required.");

        if (ComparatorChart is not null && ComparatorChart.CalculationMode != Chart.CalculationMode)
        {
            throw new InvalidOperationException(
                $"{nameof(Chart)} was calculated as {Chart.CalculationMode} and "
                + $"{nameof(ComparatorChart)} as {ComparatorChart.CalculationMode}. Both sets of "
                + "planets are drawn into the same twelve fields, so both charts have to stand in the "
                + "same zodiac. Build them with the same EphCalculationMode.");
        }
    }

    /// <summary>The color of the hover effect for the shared styles. The outer frame reaches half a line beyond the viewBox.</summary>
    protected string _rootStyle => $"--sharp-astrology-planet-hover-color: {StyleOptions.HoverColorPlanets}; overflow: visible";

    protected static string S(double value) => value.ToString(CultureInfo.InvariantCulture);

    protected static double _normalized(double longitude) => AstrologyUtility.NormalizeDegrees(longitude);

    protected static IEnumerable<(Planets? Planet, double Longitude, bool Retrograde)> _planetsOf(AstrologyChart chart)
        => chart.SupportedObjects.Select(planet => (
            (Planets?)planet,
            _normalized(chart.PositionOf(planet).Longitude),
            chart.MotionOf(planet) == Motion.Retrograde));

    /// <summary>
    /// The planets of the comparator chart and its ascendant, which is the entry without a planet. The
    /// ascendant of <see cref="Chart"/> is not in <see cref="_planetsOf"/>, because the drawing itself shows it.
    /// </summary>
    protected IEnumerable<(Planets? Planet, double Longitude, bool Retrograde)> _comparatorEntries()
    {
        if (!ShowComparator || ComparatorChart is null) return [];
        var planets = _planetsOf(ComparatorChart);
        return ComparatorChart.HousePositions is { } houses
            ? planets.Append((null, _normalized(houses.Cross[Cross.Asc]), false))
            : planets;
    }

    protected Dictionary<Houses, double> _houseCusps()
        => Chart.HousePositions!.HouseCusps
            .Where(cusp => Enum.IsDefined(cusp.Key))
            .ToDictionary(cusp => cusp.Key, cusp => _normalized(cusp.Value));
}
