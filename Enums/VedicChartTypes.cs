namespace SharpAstrology.BlazorComponents;

/// <summary>The drawings <see cref="VedicChart"/> can choose from.</summary>
public enum VedicChartTypes
{
    /// <summary>A grid of twelve boxes. The signs have fixed places and the houses move.</summary>
    SouthIndian,

    /// <summary>A square of diamonds and triangles. The houses have fixed places and the signs move.</summary>
    NorthIndian
}
