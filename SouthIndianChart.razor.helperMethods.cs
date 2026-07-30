using System.Globalization;
using SharpAstrology.DataModels;
using SharpAstrology.Enums;
using SharpAstrology.Utility;

namespace SharpAstrology.BlazorComponents;

/// <summary>
/// A south indian chart, drawn in the zodiac of the chart it is given.
/// </summary>
/// <remarks>
/// The component has no zodiac of its own. An <see cref="AstrologyChart"/> stands in exactly one
/// zodiac and <see cref="AstrologyChart.CalculationMode"/> says which one, so the longitudes are
/// drawn as they are. If you want a Vedic chart, you must enter <see cref="AstrologyChart"/> and 
/// <see cref="EphCalculationMode.Sidereal"/>.
/// </remarks>
public partial class SouthIndianChart
{
    private string S(double value) => value.ToString(CultureInfo.InvariantCulture);

    private static double _normalized(double longitude) => AstrologyUtility.NormalizeDegrees(longitude);


    private List<(Planets Planet, double Longitude, bool Retrograde)> _planetsIn(AstrologyChart? chart, Zodiac sign)
    {
        if (chart is null) return [];
        return chart.SupportedObjects
            .Select(planet => (
                Planet: planet,
                Longitude: _normalized(chart.PositionOf(planet).Longitude),
                Retrograde: chart.MotionOf(planet) == Motion.Retrograde))
            .Where(entry => AstrologyUtility.ZodiacSignOf(entry.Longitude) == sign)
            .OrderBy(entry => entry.Longitude)
            .ToList();
    }

    private List<(Planets Planet, double Longitude, bool Retrograde)> _comparatorPlanetsIn(Zodiac sign)
    {
        return ShowComparator ? _planetsIn(ComparatorChart, sign) : [];
    }

    private List<Houses> _housesIn(Zodiac sign)
    {
        if (!ShowHouses || Chart.HousePositions is null) return [];

        return _houseCusps()
            .Select(cusp => (House: cusp.Key, Longitude: _normalized(cusp.Value)))
            .Where(entry => AstrologyUtility.ZodiacSignOf(entry.Longitude) == sign)
            .OrderBy(entry => entry.Longitude)
            .Select(entry => entry.House)
            .ToList();
    }

    private IEnumerable<KeyValuePair<Houses, double>> _houseCusps()
    {
        return Chart.HousePositions!.HouseCusps.Where(cusp => Enum.IsDefined(cusp.Key));
    }

    private Houses? _ascendantHouse()
    {
        if (!ShowHouses || Chart.HousePositions is null) return null;
        if (!Chart.HousePositions.Cross.TryGetValue(Cross.Asc, out var ascendant)) return null;

        return AstrologyUtility.HouseOf(ascendant, _houseCusps().ToDictionary(cusp => cusp.Key, cusp => cusp.Value));
    }
}
