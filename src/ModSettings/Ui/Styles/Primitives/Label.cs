namespace ModSettings.Ui;

#pragma warning disable CA1067

internal readonly record struct FontSizeConfig(
    int Default,
    int Cyrillic,
    int Asian,
    int Inuktitut
)
{
    public static FontSizeConfig From(Il2Cpp.UILabel source) => new(
        source.mFontSize,
        source.mFontSizeCyrillicOverride,
        source.mFontSizeAsianOverride,
        source.mFontSizeInuktitutOverride
    );

    public void ApplyTo(Il2Cpp.UILabel target)
    {
        target.fontSize = Default;
        target.fontSizeCyrillicOverride = Cyrillic;
        target.fontSizeAsianOverride = Asian;
        target.fontSizeInuktitutOverride = Inuktitut;
    }
}

internal sealed record LabelStyle(
    int Width,
    int Height,
    UnityEngine.Color Color,
    int Depth,
    Il2Cpp.UIWidget.Pivot Pivot,

    Il2Cpp.UIFont? Font,
    FontSizeConfig FontSize,
    UnityEngine.FontStyle FontStyle,
    Il2Cpp.UILabel.Effect EffectStyle,
    Il2Cpp.UILabel.Overflow OverflowMethod
)
    : WidgetStyle(Width, Height, Color, Depth, Pivot)
{
    public static LabelStyle From(Il2Cpp.UILabel source) => new(
        source.width,
        source.height,
        source.color,
        source.depth,
        source.pivot,

        source.bitmapFont,
        FontSizeConfig.From(source),
        source.fontStyle,
        source.effectStyle,
        source.overflowMethod
    );

    public void ApplyTo(Il2Cpp.UILabel target)
    {
        target.bitmapFont = Font;
        FontSize.ApplyTo(target);
        target.fontStyle = FontStyle;
        target.effectStyle = EffectStyle;
        target.overflowMethod = OverflowMethod;

        base.ApplyTo(target);
    }
}
