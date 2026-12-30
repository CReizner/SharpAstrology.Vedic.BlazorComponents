using SharpAstrology.Enums;
using SharpAstrology.Utility;

namespace SharpAstrology.BlazorComponents;

/// <summary>
/// A north indian chart, drawn in the zodiac of the chart it is given. The fields are the houses. The
/// first one is the diamond at the top and the others follow counterclockwise.
/// </summary>
/// <remarks>
/// The houses come from the house system the chart was calculated with. Whole sign houses give a rashi
/// chart, any other system a chart whose planets stand in the houses between its cusps. The number in a
/// field then is the sign on the cusp. A chart without houses is drawn with Aries in the first field.
/// </remarks>
public partial class NorthIndianChart
{
    private const double SymbolSize = 0.09;
    private const double NumberSize = 0.04;

    /// <summary>The size of a planet symbol as long as a field has room for it.</summary>
    private const double LargestPlanet = 0.04;

    /// <summary>How far above or below the sign a row of planets stands, if the field has room there.</summary>
    private const double BesideSymbol = 0.082;

    /// <summary>How far a field reaches from its center, measured along the axes.</summary>
    private const double Reach = 0.25;

    /// <summary>The space between the planets and the lines.</summary>
    private const double Margin = 0.008;

    /// <summary>
    /// The center of every field, and the direction from there to the corner that carries the number.
    /// All fields are the same diamond. The triangles have their center on the frame, which cuts off
    /// the outer half.
    /// </summary>
    private static readonly (double X, double Y, int ToX, int ToY)[] _centers =
    [
        (0.5, 0.25, 0, 1), (0.25, 0, 0, 1), (0, 0.25, 1, 0),
        (0.25, 0.5, 1, 0), (0, 0.75, 1, 0), (0.25, 1, 0, -1),
        (0.5, 0.75, 0, -1), (0.75, 1, 0, -1), (1, 0.75, -1, 0),
        (0.75, 0.5, -1, 0), (1, 0.25, -1, 0), (0.75, 0, 0, 1)
    ];

    private readonly record struct Place(double X, double Y, double Size);

    private sealed record Field(
        Houses House, Zodiac Sign, string Outline, (double X, double Y) Symbol, (double X, double Y) Number,
        List<((Planets Planet, double Longitude, bool Retrograde) Entry, bool OfComparator, Place Place)> Planets);

    private Field[] _fields = [];

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        var cusps = Chart.HousePositions is null
            ? Enum.GetValues<Houses>().ToDictionary(house => house, house => 30.0 * ((int)house - 1))
            : _houseCusps();
        var planets = _planetsOf(Chart).Select(entry => (Entry: entry, OfComparator: false))
            .Concat(_planetsOf(ShowComparator ? ComparatorChart : null).Select(entry => (Entry: entry, OfComparator: true)))
            .ToLookup(planet => AstrologyUtility.HouseOf(planet.Entry.Longitude, cusps));

        _fields = _centers.Select((center, index) =>
        {
            var house = (Houses)(index + 1);
            var inside = planets[house]
                .OrderBy(planet => planet.OfComparator)
                .ThenBy(planet => _normalized(planet.Entry.Longitude - cusps[house]))
                .ToArray();
            var symbol = _symbolOf(center);
            return new Field(
                house,
                AstrologyUtility.ZodiacSignOf(cusps[house]),
                string.Join(" ", _outline(center).Select(corner => $"{S(corner.X)},{S(corner.Y)}")),
                (symbol.X - SymbolSize / 2, symbol.Y - SymbolSize / 2),
                (center.X + 0.2 * center.ToX - NumberSize / 2, center.Y + 0.2 * center.ToY - NumberSize / 2),
                inside.Zip(_places(center, inside.Length), (planet, place) => (planet.Entry, planet.OfComparator, place)).ToList());
        }).ToArray();
    }

    /// <summary>
    /// Puts something one unit wide in its place. The x and y of an embedded svg would be wrong here: Firefox
    /// cuts them down to 1/60 of a unit, and the whole chart is one unit wide. A transform is exact in every browser.
    /// </summary>
    private static string _at(double x, double y, double size) => $"translate({S(x)} {S(y)}) scale({S(size)})";

    // Without houses the fields are nothing but signs.
    private Task _clickField(Field field)
        => Chart.HousePositions is null ? OnClickCallback.InvokeAsync(field.Sign) : OnClickCallback.InvokeAsync(field.House);

    /// <summary>The middle of the pale sign. In a triangle it leaves the wide side along the frame to the planets.</summary>
    private static (double X, double Y) _symbolOf((double X, double Y, int ToX, int ToY) center)
        => center.X is 0 or 1 || center.Y is 0 or 1 ? (center.X + 0.12 * center.ToX, center.Y + 0.12 * center.ToY) : (center.X, center.Y);

    /// <summary>The corners of the diamond. Clamping turns the one outside of the frame into a point on the frame.</summary>
    private static IEnumerable<(double X, double Y)> _outline((double X, double Y, int ToX, int ToY) center)
        => new (double X, double Y)[] { (0, -Reach), (Reach, 0), (0, Reach), (-Reach, 0) }
            .Select(corner => (Math.Clamp(center.X + corner.X, 0, 1), Math.Clamp(center.Y + corner.Y, 0, 1)));

    /// <summary>
    /// Places for the planets of a field, in rows. A field can hold every planet of two charts, so the
    /// symbols shrink until all of them fit. Of all arrangements the one with the fewest rows is taken
    /// that is closest to its place beside the sign.
    /// </summary>
    private IEnumerable<Place> _places((double X, double Y, int ToX, int ToY) center, int count)
    {
        if (count == 0) return [];

        // The corner with the number stays free.
        const double free = 0.17;
        var top = Math.Max(Margin, center.Y - (center.ToY < 0 ? free : Reach));
        var bottom = Math.Min(1 - Margin, center.Y + (center.ToY > 0 ? free : Reach));
        var wanted = _symbolOf(center).Y + (center.ToY < 0 ? BesideSymbol : -BesideSymbol);

        for (var size = LargestPlanet;; size *= 0.95)
        {
            // The degree is wider than the symbol and stands below it.
            var (width, height) = ShowDegrees ? (size * 1.65, size * 1.6) : (size * 1.2, size * 1.15);
            for (var rows = 1; rows * height <= bottom - top; rows++)
            {
                var slack = bottom - top - rows * height;
                foreach (var start in Enumerable.Range(0, 21).Select(step => top + slack * step / 20)
                             .OrderBy(start => Math.Abs(start + rows * height / 2 - wanted)))
                {
                    var spans = Enumerable.Range(0, rows).Select(row => _span(center, free, start + row * height, height)).ToArray();
                    var room = spans.Select(span => Math.Max(0, (int)((span.Right - span.Left) / width))).ToArray();
                    if (room.Sum() < count) continue;

                    // One planet after the other goes to the row that is the emptiest so far.
                    var taken = new int[rows];
                    for (var planet = 0; planet < count; planet++)
                    {
                        taken[Enumerable.Range(0, rows).Where(row => taken[row] < room[row]).MinBy(row => (double)taken[row] / room[row])]++;
                    }
                    return spans.SelectMany((span, row) => Enumerable.Range(0, taken[row]).Select(column => new Place(
                        (span.Left + span.Right - taken[row] * width) / 2 + column * width + (width - size) / 2,
                        start + row * height,
                        size)));
                }
            }
        }
    }

    /// <summary>What a row can use of a field. The sides are straight, so its upper and lower edge decide.</summary>
    private static (double Left, double Right) _span((double X, double Y, int ToX, int ToY) center, double free, double y, double height)
    {
        var half = Reach - Margin - Math.Max(Math.Abs(y - center.Y), Math.Abs(y + height - center.Y));
        return (Math.Max(Margin, center.X - (center.ToX < 0 ? Math.Min(half, free) : half)),
            Math.Min(1 - Margin, center.X + (center.ToX > 0 ? Math.Min(half, free) : half)));
    }
}
