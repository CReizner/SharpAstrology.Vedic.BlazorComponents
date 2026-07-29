# SharpAstrology.Vedic.BlazorComponents

This package provides useful Blazor components to display information of an AstrologyChart class from the SharpAstrology.Base package in the charts of Vedic astrology.

${\color{red}This \space package \space is \space still \space experimental. \space Interfaces \space can \space change \space before \space version \space 1.0.0.}$

## SharpAstrology Packages
| Package                                                                                                                | Description                                            | Licence  |
|:-----------------------------------------------------------------------------------------------------------------------|:-------------------------------------------------------|:--------:|
| [SharpAstrology.Base](https://github.com/CReizner/SharpAstrology.Base)                                                 | Base library                                           |   MIT    |
| [SharpAstrology.SwissEph](https://github.com/CReizner/SharpAstrology.SwissEph)                                         | Ephemerides package based on SwissEphNet               | AGPL-3.0 |
| [SharpAstrology.Symbols.BlazorComponents](https://github.com/CReizner/SharpAstrology.Symbols.BlazorComponents)         | Astrological symbols as Blazor components              |   MIT    |
| [SharpAstrology.HumanDesign](https://github.com/CReizner/SharpAstrology.HumanDesign)                                   | Extensions for the Human Design system                 |   MIT    |
| [SharpAstrology.HumanDesign.BlazorComponents](https://github.com/CReizner/SharpAstrology.HumanDesign.BlazorComponents) | Human Design charts as Blazor components               |   MIT    |
| [SharpAstrology.Vedic](https://github.com/CReizner/SharpAstrology.Vedic)                                               | Extensions for Vedic astrology systems                 |   MIT    |
| [SharpAstrology.Vedic.BlazorComponents](https://github.com/CReizner/SharpAstrology.Vedic.BlazorComponents)             | Vedic astrology charts as Blazor components            |   MIT    |
| [SharpAstrology.West](https://github.com/CReizner/SharpAstrology.West)                                                 | Extensions for western astrology systems               |   MIT    |
| [SharpAstrology.West.BlazorComponents](https://github.com/CReizner/SharpAstrology.West.BlazorComponents)               | Western astrology charts as Blazor components          |   MIT    |
| [SharpAstrology.WebApp](https://github.com/CReizner/SharpAstrology.WebApp)                                             | Blazor Server app built on the SharpAstrology packages | AGPL-3.0 |

# Install
```dotnet add package SharpAstrology.Vedic.BlazorComponents```

This package depends on SharpAstrology.Vedic and on SharpAstrology.Symbols.BlazorComponents. Here is the dependency graph.

```mermaid
flowchart LR
    symbols[SharpAstrology.Symbols.BlazorComponents]-->base[SharpAstrology.Base]
    vedic[SharpAstrology.Vedic]-->base
    comp[SharpAstrology.Vedic.BlazorComponents]-->vedic
    comp-->symbols
    vedic-.->|optional|eph[SharpAstrology.SwissEph]
```

The components live in the namespace `SharpAstrology.BlazorComponents`, the same namespace SharpAstrology.West.BlazorComponents uses. Both packages can be used side by side without an alias.

# Examples
## Setup
All examples use the [SharpAstrology.SwissEph](https://github.com/CReizner/SharpAstrology.SwissEph) package.

```dotnet add package SharpAstrology.SwissEph```

Create a Blazor project with interactive server components and inject the SwissEphemeridesService.

Update the **program.cs** file.
```razor
...
using SharpAstrology.Ephemerides;

...

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<SwissEphemeridesService>();
...
```

## How can I display a south indian chart?
```razor
@using SharpAstrology.DataModels
@using SharpAstrology.Ephemerides
@using SharpAstrology.BlazorComponents
@rendermode InteractiveServer

<PageTitle>South Indian Chart Example</PageTitle>

<div style="width: 600px">
    <SouthIndianChart Chart="chart"/>
</div>

@code
{
    [Inject] SwissEphemeridesService EphService { get; set; }
    private AstrologyChart chart;

    protected override void OnInitialized()
    {
        using var eph = EphService.CreateContext();
        chart = new AstrologyChart(new DateTime(1988, 9, 4, 1, 15, 0, DateTimeKind.Utc), eph, 51.0, 11.0);
    }
}
```

The grid is fixed. Pisces sits in the top left corner, the signs run clockwise and the centre stays empty. Every box carries its sign symbol in the background, the planets that stand in that sign and the numbers of the house cusps that fall into it. The box of the ascendant is marked by two diagonal lines. A chart without location information has no houses, then the numbers and the marker stay away.

## Which zodiac does the chart use?
`ZodiacMode` decides. The default `VedicZodiacModes.Signs` takes the longitudes of the chart as they are, which is what a chart calculated with sidereal ephemerides needs. `VedicZodiacModes.Constellations` subtracts the ayanamsa of the chart, which is what a tropically calculated chart needs.

Which of the two applies cannot be read from the chart. A sidereal chart reports the same ayanamsa as a tropical one.

```razor
<SouthIndianChart Chart="chart" ZodiacMode="VedicZodiacModes.Constellations"/>
```

## Which house numbers does the chart show?
`HouseNumbering` decides. The default `VedicHouseNumberings.FromCusps` draws every house cusp in
the box its longitude falls into. A box can then carry several numbers or none. That is the right
picture for a house system that does not follow the sign boundaries, like Placidus.

A rashi chart needs `VedicHouseNumberings.WholeSignFromAscendant`. It counts the boxes from the box
of the ascendant, so every box carries exactly one number, and the cusps of the chart are not read.

```razor
<SouthIndianChart Chart="chart"
                  ZodiacMode="VedicZodiacModes.Constellations"
                  HouseNumbering="VedicHouseNumberings.WholeSignFromAscendant"/>
```

The second mode is not a matter of taste. A whole sign house is defined over sign boundaries, and
a chart calculated tropically has its first cusp on the boundary of a tropical sign. Subtract the
ayanamsa for the display and that longitude is no boundary any more. With `FromCusps` all twelve
numbers then sit one box off, together with the ascendant marker. That happens whenever the
tropical ascendant stands further into its sign than the ayanamsa, which is about a fifth of all
birth times with Lahiri.

## How can I display a chart with transits?
The planets of the second chart are drawn outside of the boxes. `ShowComparator` widens the viewBox to make room for them.

```razor
@using SharpAstrology.DataModels
@using SharpAstrology.Ephemerides
@using SharpAstrology.BlazorComponents
@rendermode InteractiveServer

<PageTitle>South Indian Transit Chart Example</PageTitle>

<div style="width: 600px">
    <SouthIndianChart Chart="chart"
                      ComparatorChart="transits"
                      ShowComparator="true"
                      OnClickCallback="(x)=>Console.WriteLine(x)"/>
</div>

@code
{
    [Inject] SwissEphemeridesService EphService { get; set; }
    private AstrologyChart chart;
    private AstrologyChart transits;

    protected override void OnInitialized()
    {
        using var eph = EphService.CreateContext();
        chart = new AstrologyChart(new DateTime(1988, 9, 4, 1, 15, 0, DateTimeKind.Utc), eph, 51.0, 11.0);
        transits = new AstrologyChart(DateTime.UtcNow, eph);
    }
}
```

`OnClickCallback` reports what was clicked. A planet hands over a `Planets`, a box a `Zodiac` and a house number a `Houses`.

## Can I change the colors?
`StyleOptions` takes a `SouthIndianChartStyleOptions`. It holds the color of the sign symbol per sign, its opacity, the color of the planets, the color of the comparator planets, the color of the grid, the color of the numbers and the color a planet takes while the pointer rests on it.

```razor
<SouthIndianChart Chart="chart" StyleOptions="options"/>

@code
{
    private SouthIndianChartStyleOptions options = new()
    {
        ColorPlanets = "#040E23",
        HoverColorPlanets = "cyan"
    };
}
```
