using UnityEngine;

namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents the base visual and layout template of an NGUI <see cref="Il2Cpp.UIWidget"/>.
/// </summary>
internal readonly record struct WidgetStyle(
    // Widget's width in pixels.
    int Width,
    // Widget's height in pixels.
    int Height,
    // Controls the rendering order.
    int Depth,
    // Color used by the widget.
    Color Color,
    // Specifies where the widget's pivot point should be.
    Il2Cpp.UIWidget.Pivot Pivot
)
{
    /// <summary>
    /// Creates a style snapshot from an existing NGUI widget.
    /// </summary>
    public static WidgetStyle From(Il2Cpp.UIWidget source) => new(
        Width: source.width,
        Height: source.height,
        Depth: source.depth,
        Color: source.color,
        Pivot: source.pivot
    );

    /// <summary>
    /// Applies this style to a target widget.
    /// </summary>
    public void ApplyTo(Il2Cpp.UIWidget target)
    {
        // Use rawPivot instead of pivot so NGUI doesn't shift localPosition.
        target.rawPivot = Pivot;
        target.SetDimensions(Width, Height);
        target.depth = Depth;
        target.color = Color;
    }
}
