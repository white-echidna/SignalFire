namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents the visual template of an NGUI <see cref="Il2Cpp.UIBasicSprite"/>.
/// </summary>
internal record BasicSpriteStyle(
    int Width,
    int Height,
    int Depth,
    UnityEngine.Color Color,
    Il2Cpp.UIWidget.Pivot Pivot,

    Il2Cpp.UIBasicSprite.Type Type,
    Il2Cpp.UIBasicSprite.Flip Flip
)
    : WidgetStyle(Width, Height, Depth, Color, Pivot)
{
    /// <summary>
    /// Creates a basic sprite style snapshot from an existing NGUI basic sprite.
    /// </summary>
    public static BasicSpriteStyle From(Il2Cpp.UIBasicSprite source) => new(
        source.width,
        source.height,
        source.depth,
        source.color,
        source.pivot,

        source.type,
        source.flip
    );

    /// <summary>
    /// Applies this basic sprite style to a target basic sprite.
    /// </summary>
    public void ApplyTo(Il2Cpp.UIBasicSprite target)
    {
        target.type = Type;
        target.flip = Flip;

        base.ApplyTo(target);
    }
}

/// <summary>
/// Represents the visual template of an NGUI <see cref="Il2Cpp.UISprite"/>.
/// </summary>
internal sealed record SpriteStyle(
    int Width,
    int Height,
    int Depth,
    UnityEngine.Color Color,
    Il2Cpp.UIWidget.Pivot Pivot,

    Il2Cpp.UIBasicSprite.Type Type,
    Il2Cpp.UIBasicSprite.Flip Flip,

    Il2Cpp.UIAtlas? Atlas,
    string SpriteName
)
    : BasicSpriteStyle(Width, Height, Depth, Color, Pivot, Type, Flip)
{
    /// <summary>
    /// Creates a sprite style snapshot from an existing NGUI sprite.
    /// </summary>
    public static SpriteStyle From(Il2Cpp.UISprite source) => new(
        source.width,
        source.height,
        source.depth,
        source.color,
        source.pivot,

        source.type,
        source.flip,

        source.atlas,
        source.spriteName
    );

    /// <summary>
    /// Applies this sprite style to a target sprite.
    /// </summary>
    public void ApplyTo(Il2Cpp.UISprite target)
    {
        target.atlas = Atlas;
        target.spriteName = SpriteName;

        base.ApplyTo(target);
    }
}
