using System.Globalization;
using SharpAstrology.DataModels;
using SharpAstrology.Enums;
using SharpAstrology.Utility;

namespace SharpAstrology.BlazorComponents;

public partial class SouthIndianChart
{
    private string S(double value) => value.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// Translates a longitude into the chosen zodiac.
    /// </summary>
    /// <remarks>
    /// PositionOf(planet, true) is avoided on purpose. That overload subtracts the ayanamsa
    /// on the stored PlanetPosition, and PlanetPosition is a class. The subtraction would
    /// stay on the chart and repeat with every call.
    /// </remarks>
    private double _inChosenZodiac(AstrologyChart chart, double longitude)
    {
        var result = ZodiacMode == VedicZodiacModes.Constellations
            ? AstrologyUtility.SubtractDegree(longitude, chart.Ayanamsa)
            : longitude;
        return AstrologyUtility.NormalizeDegrees(result);
    }

    /// <summary>
    /// The planets of a chart that stand in the given sign, sorted by longitude.
    /// The chart itself hands out its planets in the order the ephemerides were asked,
    /// which is not stable enough for a drawing.
    /// </summary>
    private List<(Planets Planet, double Longitude, bool Retrograde)> _planetsIn(AstrologyChart? chart, Zodiac sign)
    {
        if (chart is null) return [];
        return chart.SupportedObjects
            .Select(planet => (
                Planet: planet,
                Longitude: _inChosenZodiac(chart, chart.PositionOf(planet).Longitude),
                Retrograde: chart.MotionOf(planet) == Motion.Retrograde))
            .Where(entry => AstrologyUtility.ZodiacSignOf(entry.Longitude) == sign)
            .OrderBy(entry => entry.Longitude)
            .ToList();
    }

    /// <summary>
    /// The planets of the comparator chart that stand in the given sign.
    /// </summary>
    private List<(Planets Planet, double Longitude, bool Retrograde)> _comparatorPlanetsIn(Zodiac sign)
    {
        return ShowComparator ? _planetsIn(ComparatorChart, sign) : [];
    }

    /// <summary>
    /// The sign the ascendant stands in, in the chosen zodiac. Null if the chart carries no
    /// house data.
    /// </summary>
    private Zodiac? _ascendantSign()
    {
        if (Chart.HousePositions is null) return null;
        if (!Chart.HousePositions.Cross.TryGetValue(Cross.Asc, out var ascendant)) return null;
        return AstrologyUtility.ZodiacSignOf(_inChosenZodiac(Chart, ascendant));
    }

    /// <summary>
    /// The house numbers the given sign carries.
    /// </summary>
    /// <remarks>
    /// With <see cref="VedicHouseNumberings.WholeSignFromAscendant"/> the number is counted from
    /// the sign of the ascendant and every box gets exactly one. The cusps of the chart are not
    /// read at all, because a whole sign cusp calculated in the tropical zodiac is no sign
    /// boundary in the sidereal one.
    /// </remarks>
    private List<Houses> _housesIn(Zodiac sign)
    {
        if (!ShowHouses || Chart.HousePositions is null) return [];

        if (HouseNumbering == VedicHouseNumberings.WholeSignFromAscendant)
        {
            var lagna = _ascendantSign();
            if (lagna is null) return [];
            return [VedicAstrologyUtility.WholeSignHouseOf(sign, lagna.Value)];
        }

        return _houseCusps()
            .Select(cusp => (House: cusp.Key, Longitude: _inChosenZodiac(Chart, cusp.Value)))
            .Where(entry => AstrologyUtility.ZodiacSignOf(entry.Longitude) == sign)
            .OrderBy(entry => entry.Longitude)
            .Select(entry => entry.House)
            .ToList();
    }

    /// <summary>
    /// The house cusps of the chart, without keys outside of House1 to House12.
    /// </summary>
    /// <remarks>
    /// The filter is defensive. Up to 0.1.0-preview.3 WesternAstrologyChart wrote an
    /// additional key 0 into the dictionary of the chart it received, and on a page that
    /// shows both components on one chart that key appeared here as a thirteenth house.
    /// </remarks>
    private IEnumerable<KeyValuePair<Houses, double>> _houseCusps()
    {
        return Chart.HousePositions!.HouseCusps.Where(cusp => Enum.IsDefined(cusp.Key));
    }

    /// <summary>
    /// The house the ascendant falls into. The box of that house carries the two diagonal lines.
    /// </summary>
    private Houses? _ascendantHouse()
    {
        if (!ShowHouses || Chart.HousePositions is null) return null;
        if (!Chart.HousePositions.Cross.TryGetValue(Cross.Asc, out var ascendant)) return null;

        // The count of the other numbering starts at the box of the ascendant, so the first
        // house is the marked one by definition.
        if (HouseNumbering == VedicHouseNumberings.WholeSignFromAscendant) return Houses.House1;

        return AstrologyUtility.HouseOf(ascendant, _houseCusps().ToDictionary(cusp => cusp.Key, cusp => cusp.Value));
    }
}
