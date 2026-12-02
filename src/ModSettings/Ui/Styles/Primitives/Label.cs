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
        source.mFontSize,
        source.mFontSizeCyrillicOverride,
        source.mFontSizeAsianOverride,
        source.mFontSizeInuktitutOverride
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
/// Represents the visual template of an NGUI <see cref="Il2Cpp.UILabel"/>.
/// </summary>
internal sealed record LabelStyle(
    int Width,
    int Height,
    int Depth,
    Color Color,
    Il2Cpp.UIWidget.Pivot Pivot,

    Il2Cpp.UIFont? Font,
    FontSizeConfig FontSize,
    Vector2Int Spacing,
    FontStyle FontStyle,
    Il2Cpp.NGUIText.Alignment Alignment,
    Il2Cpp.UILabel.Effect EffectStyle,
    Color EffectColor,
    Vector2 EffectDistance,
    Il2Cpp.UILabel.Overflow OverflowMethod,
    Il2Cpp.UILabel.Crispness KeepCrispWhenShrunk,
    int MaxLineCount
) : WidgetStyle(Width, Height, Depth, Color, Pivot)
{
    /// <summary>
    /// Creates a label style snapshot from an existing NGUI label.
    /// </summary>
    public static LabelStyle From(Il2Cpp.UILabel source) => new(
        Width: source.width,
        Height: source.height,
        Depth: source.depth,
        Color: source.color,
        Pivot: source.pivot,

        Font: source.bitmapFont,
        FontSize: FontSizeConfig.From(source),
        Spacing: new Vector2Int(source.spacingX, source.spacingY),
        FontStyle: source.fontStyle,
        Alignment: source.alignment,
        EffectStyle: source.effectStyle,
        EffectColor: source.effectColor,
        EffectDistance: source.effectDistance,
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
        target.effectStyle = EffectStyle;
        target.effectColor = EffectColor;
        target.effectDistance = EffectDistance;
        target.overflowMethod = OverflowMethod;
        target.keepCrispWhenShrunk = KeepCrispWhenShrunk;
        target.maxLineCount = MaxLineCount;

        base.ApplyTo(target);
    }
}
