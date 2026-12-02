using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Describes the visual template of breadcrumbs.
/// </summary>
internal sealed record BreadcrumbsStyle(
    LabelStyle? Label,
    SpriteStyle? Arrow,
    int ArrowLeftOffset,
    int ArrowRightOffset,
    int ArrowBottomOffset,
    int ArrowTopOffset,
    int LabelLeftOffset
)
{
    /// <summary>
    /// The breadcrumbs style with default values.
    /// </summary>
    public static readonly BreadcrumbsStyle Default = new(
        Label: null,
        Arrow: null,
        ArrowLeftOffset: 2,
        ArrowRightOffset: 44,
        ArrowBottomOffset: -9,
        ArrowTopOffset: 9,
        LabelLeftOffset: 6
    );
}
