using UnityEngine;

namespace ModSettings.Ui;

internal sealed record OptionRowStyle(
    LabelStyle? Name = null,
    SpriteStyle? Highlight = null,
    Vector3 HighlightOffset = default,
    float ControlCenterX = 474f
)
{
    public static readonly OptionRowStyle Empty = new();
}

internal sealed record OptionDescriptionStyle(
    LabelStyle? Label = null,
    float OffsetX = 655f
)
{
    public static readonly OptionDescriptionStyle Empty = new();
}

internal sealed record OptionListStyle(
    OptionRowStyle Row,
    OptionDescriptionStyle Description,
    ScrollbarStyle Scrollbar,
    LabelStyle? SectionHeader = null,
    float RowSpacing = 33f
)
{
    public static readonly OptionListStyle Empty = new(
        Row: OptionRowStyle.Empty,
        Description: OptionDescriptionStyle.Empty,
        Scrollbar: ScrollbarStyle.Empty
    );
}
