using UnityEngine;

using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Describes the alpha fade transition of a row highlight.
/// </summary>
internal readonly record struct TweenAlphaStyle(
    float From,
    float To,
    float Duration,
    bool IgnoreTimeScale
)
{
    public static readonly TweenAlphaStyle Default = new(
        From: 0f,
        To: 0.1f,
        Duration: 0.2f,
        IgnoreTimeScale: true
    );
}

/// <summary>
/// Represents the visual template of an option row.
/// </summary>
internal sealed record OptionRowStyle(
    LabelStyle? Name,
    SpriteStyle? Highlight,
    Vector3 HighlightOffset,
    Vector2 ControlOffset,
    Vector2Int HitAreaSize,
    TweenAlphaStyle HighlightFade
)
{
    /// <summary>
    /// The default option row style.
    /// </summary>
    public static readonly OptionRowStyle Default = new(
        Name: null,
        Highlight: null,
        HighlightOffset: new Vector3(800f, 2f, 0f),
        ControlOffset: new Vector2(474f, 0f),
        HitAreaSize: new Vector2Int(634, 33),
        HighlightFade: TweenAlphaStyle.Default
    );
}

/// <summary>
/// Represents the visual template of an option description.
/// </summary>
internal sealed record OptionDescriptionStyle(
    LabelStyle? Label,
    float OffsetX
)
{
    /// <summary>
    /// The default option description style.
    /// </summary>
    public static readonly OptionDescriptionStyle Default = new(
        Label: null,
        OffsetX: 655f
    );
}

/// <summary>
/// Represents the visual template of an option list.
/// </summary>
internal sealed record OptionListStyle(
    AnchorStyle Anchor,
    Vector3 FirstRowOffset,
    OptionRowStyle Row,
    OptionDescriptionStyle Description,
    ScrollbarStyle Scrollbar,
    BackgroundStyle Background,
    LabelStyle? SectionHeader,
    float RowSpacing,
    float ViewportHeight,
    float ClipSoftnessY
)
{
    /// <summary>
    /// The default option list style.
    /// </summary>
    public static readonly OptionListStyle Default = new(
        Anchor: new AnchorStyle(
            Side: Il2Cpp.UIAnchor.Side.TopLeft,
            RelativeOffset: new Vector2(0.13f, -0.256f),
            PixelOffset: Vector2.zero
        ),
        FirstRowOffset: new Vector3(1f, 0f, 0f),
        Row: OptionRowStyle.Default,
        Description: OptionDescriptionStyle.Default,
        Scrollbar: ScrollbarStyle.Default,
        Background: BackgroundStyle.Default,
        SectionHeader: null,
        RowSpacing: 33f,
        ViewportHeight: 480f,
        ClipSoftnessY: 8f
    );
}
