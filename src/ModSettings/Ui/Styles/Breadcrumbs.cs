using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Represents the 4-side anchor offsets of a breadcrumb separator arrow.
/// </summary>
internal readonly record struct BreadcrumbsArrowOffsets(
    int Left,
    int Right,
    int Bottom,
    int Top
)
{
    public static readonly BreadcrumbsArrowOffsets Default = new(
        Left: 2,
        Right: 44,
        Bottom: -9,
        Top: 9
    );
}

/// <summary>
/// Describes the visual template of breadcrumbs.
/// </summary>
internal sealed record BreadcrumbsStyle(
    LabelStyle? Label,
    SpriteStyle? Arrow,
    BreadcrumbsArrowOffsets ArrowOffsets,
    int LabelLeftOffset
)
{
    /// <summary>
    /// The breadcrumbs style with default values.
    /// </summary>
    public static readonly BreadcrumbsStyle Default = new(
        Label: null,
        Arrow: null,
        ArrowOffsets: BreadcrumbsArrowOffsets.Default,
        LabelLeftOffset: 6
    );
}
