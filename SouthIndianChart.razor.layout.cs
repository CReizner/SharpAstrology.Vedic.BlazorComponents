using SharpAstrology.Enums;

namespace SharpAstrology.BlazorComponents;

public partial class SouthIndianChart
{
    /// <summary>
    /// The twelve boxes in drawing order. The grid of a south indian chart is fixed.
    /// Pisces sits in the top left corner, the signs run clockwise and the centre stays empty.
    /// </summary>
    private static readonly (double X, double Y, Zodiac Sign)[] _grid =
    [
        (0, 0, Zodiac.Pisces), (0.25, 0, Zodiac.Aries), (0.5, 0, Zodiac.Taurus), (0.75, 0, Zodiac.Gemini),
        (0, 0.25, Zodiac.Aquarius), (0.75, 0.25, Zodiac.Cancer),
        (0, 0.5, Zodiac.Capricorn), (0.75, 0.5, Zodiac.Leo),
        (0, 0.75, Zodiac.Sagittarius), (0.25, 0.75, Zodiac.Scorpio), (0.5, 0.75, Zodiac.Libra), (0.75, 0.75, Zodiac.Virgo)
    ];

    /// <summary>
    /// The places a planet can take inside a box, in the coordinates of the box.
    /// </summary>
    private static readonly (string X, string Y)[] _positionPlanets =
    [
        ("0", "0"), ("0.2", "0.2"), ("0.4", "0.4"), ("0.6", "0.6"), ("0.8", "0.8"), ("0.2", "0"), ("0.4", "0.2"),
        ("0.6", "0.4"), ("0.8", "0.6"), ("0.4", "0"), ("0.6", "0.2"), ("0.8", "0.4"), ("0.6", "0"), ("0.8", "0.2"),
        ("0.8", "0")
    ];

    /// <summary>
    /// The places a house number can take inside a box, in the coordinates of the box.
    /// </summary>
    private static readonly (string X, string Y)[] _positionHouses =
        [("0.1", "0.5"), ("0.2", "0.6"), ("0.3", "0.7"), ("0.4", "0.8")];

    /// <summary>
    /// The places a planet of the comparator chart can take, outside of its box.
    /// Every box has its own list, because a box on the edge of the grid has other
    /// free sides than a box in a corner.
    /// </summary>
    private static readonly Dictionary<Zodiac, (string X, string Y)[]> _positionComparatorPlanets = new()
    {
        [Zodiac.Pisces] =
        [
            ("-0.2", "0.8"), ("-0.2", "0.6"), ("-0.2", "0.4"), ("-0.2", "0.2"), ("-0.2", "0"),
            ("-0.2", "-0.2"), ("0", "-0.2"), ("0.2", "-0.2"), ("0.4", "-0.2"), ("0.6", "-0.2"), ("0.8", "-0.2")
        ],
        [Zodiac.Aries] =
        [
            ("0", "-0.2"), ("0.2", "-0.2"), ("0.4", "-0.2"), ("0.6", "-0.2"), ("0.8", "-0.2"),
            ("0.8", "1"), ("0.6", "1"), ("0.4", "1"), ("0.2", "1"), ("0", "1")
        ],
        [Zodiac.Taurus] =
        [
            ("0", "-0.2"), ("0.2", "-0.2"), ("0.4", "-0.2"), ("0.6", "-0.2"), ("0.8", "-0.2"),
            ("0", "1"), ("0.2", "1"), ("0.4", "1"), ("0.6", "1"), ("0.8", "1")
        ],
        [Zodiac.Gemini] =
        [
            ("0", "-0.2"), ("0.2", "-0.2"), ("0.4", "-0.2"), ("0.6", "-0.2"), ("0.8", "-0.2"), ("1", "-0.2"),
            ("1", "0"), ("1", "0.2"), ("1", "0.4"), ("1", "0.6"), ("1", "0.8")
        ],
        [Zodiac.Cancer] =
        [
            ("1", "0"), ("1", "0.2"), ("1", "0.4"), ("1", "0.6"), ("1", "0.8"),
            ("-0.2", "0.8"), ("-0.2", "0.6"), ("-0.2", "0.4"), ("-0.2", "0.2"), ("-0.2", "0")
        ],
        [Zodiac.Leo] =
        [
            ("1", "0"), ("1", "0.2"), ("1", "0.4"), ("1", "0.6"), ("1", "0.8"),
            ("-0.2", "0"), ("-0.2", "0.2"), ("-0.2", "0.4"), ("-0.2", "0.6"), ("-0.2", "0.8")
        ],
        [Zodiac.Virgo] =
        [
            ("1", "0"), ("1", "0.2"), ("1", "0.4"), ("1", "0.6"), ("1", "0.8"), ("1", "1"),
            ("0.8", "1"), ("0.6", "1"), ("0.4", "1"), ("0.2", "1"), ("0", "1")
        ],
        [Zodiac.Libra] =
        [
            ("0.8", "1"), ("0.6", "1"), ("0.4", "1"), ("0.2", "1"), ("0", "1"),
            ("0", "-0.2"), ("0.2", "-0.2"), ("0.4", "-0.2"), ("0.6", "-0.2"), ("0.8", "-0.2")
        ],
        [Zodiac.Scorpio] =
        [
            ("0.8", "1"), ("0.6", "1"), ("0.4", "1"), ("0.2", "1"), ("0", "1"),
            ("0.8", "-0.2"), ("0.6", "-0.2"), ("0.4", "-0.2"), ("0.2", "-0.2"), ("0", "-0.2")
        ],
        [Zodiac.Sagittarius] =
        [
            ("0.8", "1"), ("0.6", "1"), ("0.4", "1"), ("0.2", "1"), ("0", "1"), ("-0.2", "1"),
            ("-0.2", "0.8"), ("-0.2", "0.6"), ("-0.2", "0.4"), ("-0.2", "0.2"), ("-0.2", "0")
        ],
        [Zodiac.Capricorn] =
        [
            ("-0.2", "0.8"), ("-0.2", "0.6"), ("-0.2", "0.4"), ("-0.2", "0.2"), ("-0.2", "0"),
            ("1", "0"), ("1", "0.2"), ("1", "0.4"), ("1", "0.6"), ("1", "0.8")
        ],
        [Zodiac.Aquarius] =
        [
            ("-0.2", "0.8"), ("-0.2", "0.6"), ("-0.2", "0.4"), ("-0.2", "0.2"), ("-0.2", "0"),
            ("1", "0.8"), ("1", "0.6"), ("1", "0.4"), ("1", "0.2"), ("1", "0")
        ]
    };
}
