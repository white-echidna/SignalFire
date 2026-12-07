using UnityEngine;

namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Holds the font sizes for different language groups.
/// </summary>
internal readonly record struct FontSizeConfig(
    int Default,
    int Cyrillic,
    int Asian,
    int Inuktitut
)
{
    /// <summary>
    /// Returns the largest font size across all language overrides.
    /// </summary>
    public int Max => Math.Max(
        Math.Max(Default, Cyrillic),
        Math.Max(Asian, Inuktitut)
    );

    /// <summary>
    /// Creates a font size configuration snapshot from an existing NGUI label.
    /// </summary>
    public static FontSizeConfig From(Il2Cpp.UILabel source) => new(
        Default: source.mFontSize,
        Cyrillic: source.mFontSizeCyrillicOverride,
        Asian: source.mFontSizeAsianOverride,
        Inuktitut: source.mFontSizeInuktitutOverride
    );

    /// <summary>
    /// Applies this font size configuration to a target label.
    /// </summary>
    public void ApplyTo(Il2Cpp.UILabel target)
    {
        target.fontSize = Default;
        target.fontSizeCyrillicOverride = Cyrillic;
        target.fontSizeAsianOverride = Asian;
        target.fontSizeInuktitutOverride = Inuktitut;
    }
}

/// <summary>
/// Represents the shadow or outline effect configuration of an NGUI <see cref="Il2Cpp.UILabel"/>.
/// </summary>
internal readonly record struct LabelEffectStyle(
    // What effect is used by the label.
    Il2Cpp.UILabel.Effect Style,
    // Color used by the effect.
    Color Color,
    // Effect distance in pixels.
    Vector2 Distance
)
{
    public static readonly LabelEffectStyle None = new(
        Style: Il2Cpp.UILabel.Effect.None,
        Color: Color.black,
        Distance: Vector2.one
    );

    public static LabelEffectStyle From(Il2Cpp.UILabel source) => new(
        Style: source.effectStyle,
        Color: source.effectColor,
        Distance: source.effectDistance
    );

    public void ApplyTo(Il2Cpp.UILabel target)
    {
        target.effectStyle = Style;
        target.effectColor = Color;
        target.effectDistance = Distance;
    }
}

/// <summary>
/// Represents the visual template of an NGUI <see cref="Il2Cpp.UILabel"/>.
/// </summary>
internal sealed record LabelStyle(
    WidgetStyle Widget,

    Il2Cpp.UIFont? Font,
    FontSizeConfig FontSize,
    FontStyle FontStyle,
    // Additional spacing between characters when printing text.
    Vector2Int Spacing,
    // Text alignment option.
    Il2Cpp.NGUIText.Alignment Alignment,
    LabelEffectStyle Effect,
    // Controls the label's behaviour when its content doesn't fit the bounds.
    Il2Cpp.UILabel.Overflow OverflowMethod,
    // Whether the label will keep its content crisp even when shrunk.
    Il2Cpp.UILabel.Crispness KeepCrispWhenShrunk,
    // The max number of lines to be displayed for the label.
    int MaxLineCount
)
{
    /// <summary>
    /// Creates a label style snapshot from an existing NGUI label.
    /// </summary>
    public static LabelStyle From(Il2Cpp.UILabel source) => new(
        Widget: WidgetStyle.From(source),

        Font: source.bitmapFont,
        FontSize: FontSizeConfig.From(source),
        FontStyle: source.fontStyle,
        Spacing: new Vector2Int(source.spacingX, source.spacingY),
        Alignment: source.alignment,
        Effect: LabelEffectStyle.From(source),
        OverflowMethod: source.overflowMethod,
        KeepCrispWhenShrunk: source.keepCrispWhenShrunk,
        MaxLineCount: source.maxLineCount
    );

    /// <summary>
    /// Applies this label style to a target label.
    /// </summary>
    public void ApplyTo(Il2Cpp.UILabel target)
    {
        target.bitmapFont = Font;
        FontSize.ApplyTo(target);
        target.spacingX = Spacing.x;
        target.spacingY = Spacing.y;
        target.fontStyle = FontStyle;
        target.alignment = Alignment;
        Effect.ApplyTo(target);
        target.overflowMethod = OverflowMethod;
        target.keepCrispWhenShrunk = KeepCrispWhenShrunk;
        target.maxLineCount = MaxLineCount;

        Widget.ApplyTo(target);
    }
}
