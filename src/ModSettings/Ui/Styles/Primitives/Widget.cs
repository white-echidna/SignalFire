namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents the visual template of an NGUI <see cref="Il2Cpp.UIWidget"/>.
/// </summary>
internal record WidgetStyle(
    int Width,
    int Height,
    int Depth,
    UnityEngine.Color Color,
    Il2Cpp.UIWidget.Pivot Pivot
)
{
    /// <summary>
    /// Creates a style snapshot from an existing NGUI widget.
    /// </summary>
    public static WidgetStyle From(Il2Cpp.UIWidget source) => new(
        source.width,
        source.height,
        source.depth,
        source.color,
        source.pivot
    );

    /// <summary>
    /// Applies this style to a target widget.
    /// </summary>
    public void ApplyTo(Il2Cpp.UIWidget target)
    {
        target.rawPivot = Pivot;
        target.width = Width;
        target.height = Height;
        target.depth = Depth;
        target.color = Color;
    }
}
