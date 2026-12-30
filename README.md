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

## Install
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

## Examples
### Setup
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
@using SharpAstrology.Enums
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
        using var eph = EphService.CreateContext(Ayanamsas.Lahiri);
        chart = new AstrologyChart(new DateTime(1988, 9, 4, 1, 15, 0, DateTimeKind.Utc), eph,
            51.0, 11.0, mode: EphCalculationMode.Sidereal);
    }
}
```

![Astro Chart](https://github.com/CReizner/SharpAstrology.Vedic.BlazorComponents/blob/main/.github_assets/vedic_chart.png)

## How can I display a north indian chart?
`NorthIndianChart` takes the same parameters. `VedicChart` draws either of the two, which helps if your users may choose.

```razor
<NorthIndianChart Chart="chart"/>

<VedicChart Type="VedicChartTypes.NorthIndian" Chart="chart"/>
```

Here the houses have fixed places. The first house is the diamond at the top and the others follow counterclockwise. The number in a
field names its sign, one for Aries and twelve for Pisces.

The houses come from the house system of the chart. Build it with `HouseSystems.WholeSign` for a rashi chart. With any other system the
planets stand in the houses between its cusps, and the number names the sign on the cusp. A chart without a birth place has no houses, so
it is drawn with Aries in the first field.

## Which zodiac does the chart use?
The one the chart was calculated in. The component has no zodiac of its own. An `AstrologyChart`
stands in exactly one zodiac, `chart.CalculationMode` says which one, and the component draws the
longitudes as they are.

Vedic astrology works in the constellations, so a rashi chart is built with
`EphCalculationMode.Sidereal`, as in the example above. The ayanamsa of the ephemerides says where
Aries begins, and `CreateContext` takes the one you want. A tropically calculated chart is allowed as well. A transit chart has to stand in the same zodiac as the chart.

## How can I display a chart with transits?
A south indian chart draws the planets of the second chart outside of the boxes, and `ShowComparator` widens the viewBox to make room for them.
A north indian chart draws them into the houses of the first chart, in a color of their own.

```razor
@using SharpAstrology.DataModels
@using SharpAstrology.Enums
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
        using var eph = EphService.CreateContext(Ayanamsas.Lahiri);
        chart = new AstrologyChart(new DateTime(1988, 9, 4, 1, 15, 0, DateTimeKind.Utc), eph,
            51.0, 11.0, mode: EphCalculationMode.Sidereal);
        transits = new AstrologyChart(DateTime.UtcNow, eph, mode: EphCalculationMode.Sidereal);
    }
}
```

Both charts have to stand in the same zodiac, so the mode is given twice.

`OnClickCallback` reports what was clicked. A planet hands over a `Planets`, a sign a `Zodiac` and a house a `Houses`. The boxes of a south indian chart are the signs and its
numbers the houses. In a north indian chart it is the other way round.
A second chart that was calculated for a place also shows its ascendant, as `AC` among its planets and in their color. A
transit without a place has none.

Set `OnComparatorPlanetClick` to get the planets of the second chart separately. Without it `OnClickCallback` reports them too,
and nothing tells the two charts apart.

<!--
## Can I change the colors?
`StyleOptions` takes a `VedicChartStyleOptions`. It holds the color of the sign symbol per sign, its opacity, the color of the planets, the color of the comparator planets, the color of the grid, the color of the numbers and the color a planet takes while the pointer rests on it.

```razor
<SouthIndianChart Chart="chart" StyleOptions="options"/>

@code
{
    private VedicChartStyleOptions options = new()
    {
        ColorPlanets = "#040E23",
        HoverColorPlanets = "cyan"
    };
}
```
-->
