namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents the visual template of an NGUI <see cref="Il2Cpp.UISprite"/>.
/// </summary>
internal sealed record SpriteStyle(
    WidgetStyle Widget,

    // Atlas used by this widget.
    Il2Cpp.UIAtlas? Atlas,
    // Sprite within the atlas used to draw this widget.
    string SpriteName,

    // How the sprite is drawn.
    Il2Cpp.UIBasicSprite.Type Type = Il2Cpp.UIBasicSprite.Type.Simple,
    // Sprite flip setting.
    Il2Cpp.UIBasicSprite.Flip Flip = Il2Cpp.UIBasicSprite.Flip.Nothing
)
{
    /// <summary>
    /// Creates a sprite style snapshot from an existing NGUI sprite.
    /// </summary>
    public static SpriteStyle From(Il2Cpp.UISprite source) => new(
        Widget: WidgetStyle.From(source),

        Atlas: source.atlas,
        SpriteName: source.spriteName ?? string.Empty,

        Type: source.type,
        Flip: source.flip
    );

    /// <summary>
    /// Applies this sprite style to a target sprite.
    /// </summary>
    public void ApplyTo(Il2Cpp.UISprite target)
    {
        target.atlas = Atlas;
        target.spriteName = SpriteName;

        target.type = Type;
        target.flip = Flip;

        Widget.ApplyTo(target);
    }
}
