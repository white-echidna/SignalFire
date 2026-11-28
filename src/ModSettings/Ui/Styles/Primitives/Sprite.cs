namespace ModSettings.Ui;

#pragma warning disable CA1067

internal record BasicSpriteStyle(
    int Width,
    int Height,
    UnityEngine.Color Color,
    int Depth,
    Il2Cpp.UIWidget.Pivot Pivot,

    Il2Cpp.UIBasicSprite.Type Type,
    Il2Cpp.UIBasicSprite.Flip Flip
)
    : WidgetStyle(Width, Height, Color, Depth, Pivot)
{
    public static BasicSpriteStyle From(Il2Cpp.UIBasicSprite source) => new(
        source.width,
        source.height,
        source.color,
        source.depth,
        source.pivot,

        source.type,
        source.flip
    );

    public void ApplyTo(Il2Cpp.UIBasicSprite target)
    {
        target.type = Type;
        target.flip = Flip;

        base.ApplyTo(target);
    }
}

internal sealed record SpriteStyle(
    int Width,
    int Height,
    UnityEngine.Color Color,
    int Depth,
    Il2Cpp.UIWidget.Pivot Pivot,

    Il2Cpp.UIBasicSprite.Type Type,
    Il2Cpp.UIBasicSprite.Flip Flip,

    Il2Cpp.UIAtlas? Atlas,
    string SpriteName
)
    : BasicSpriteStyle(Width, Height, Color, Depth, Pivot, Type, Flip)
{
    public static SpriteStyle From(Il2Cpp.UISprite source) => new(
        source.width,
        source.height,
        source.color,
        source.depth,
        source.pivot,

        source.type,
        source.flip,

        source.atlas,
        source.spriteName
    );

    public void ApplyTo(Il2Cpp.UISprite target)
    {
        target.atlas = Atlas;
        target.spriteName = SpriteName;

        base.ApplyTo(target);
    }
}
