using SharpAstrology.DataModels;
using SharpAstrology.Enums;
using SharpAstrology.Utility;

namespace SharpAstrology.BlazorComponents;

/// <summary>
/// A south indian chart, drawn in the zodiac of the chart it is given. The boxes are the signs.
/// </summary>
public partial class SouthIndianChart
{
    private static List<(Planets Planet, double Longitude, bool Retrograde)> _planetsIn(AstrologyChart? chart, Zodiac sign)
        => _planetsOf(chart)
            .Where(entry => AstrologyUtility.ZodiacSignOf(entry.Longitude) == sign)
            .OrderBy(entry => entry.Longitude)
            .ToList();

    private List<(Planets Planet, double Longitude, bool Retrograde)> _comparatorPlanetsIn(Zodiac sign)
    {
        return ShowComparator ? _planetsIn(ComparatorChart, sign) : [];
    }

    private List<Houses> _housesIn(Zodiac sign)
    {
        if (!ShowHouses || Chart.HousePositions is null) return [];

        return _houseCusps()
            .Where(cusp => AstrologyUtility.ZodiacSignOf(cusp.Value) == sign)
            .OrderBy(cusp => cusp.Value)
            .Select(cusp => cusp.Key)
            .ToList();
    }

    private Houses? _ascendantHouse()
    {
        if (!ShowHouses || Chart.HousePositions is null) return null;
        if (!Chart.HousePositions.Cross.TryGetValue(Cross.Asc, out var ascendant)) return null;

        return AstrologyUtility.HouseOf(ascendant, _houseCusps());
    }
}
