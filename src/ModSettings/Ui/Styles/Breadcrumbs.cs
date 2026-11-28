namespace ModSettings.Ui;

internal sealed record BreadcrumbsStyle(
    LabelStyle? Label = null,
    SpriteStyle? Arrow = null,
    float Gap = 6f
)
{
    public static readonly BreadcrumbsStyle Empty = new();
}
