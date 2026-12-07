using UnityEngine;

using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Describes a single arrow button (sprite and position offset) of a combo box.
/// </summary>
internal readonly record struct ComboBoxArrowStyle(
    SpriteStyle? Sprite,
    Vector2 Offset
);

/// <summary>
/// Describes the visual template of a combo box.
/// </summary>
internal sealed record ComboBoxStyle(
    LabelStyle? Value,
    ComboBoxArrowStyle LeftArrow,
    ComboBoxArrowStyle RightArrow,
    ButtonColorStyle ArrowButtonColors,
    Vector2 ArrowColliderSize
)
{
    /// <summary>
    /// The combo box style with default values.
    /// </summary>
    public static readonly ComboBoxStyle Default = new(
        Value: null,
        LeftArrow: new ComboBoxArrowStyle(null, new Vector2(-120f, 0f)),
        RightArrow: new ComboBoxArrowStyle(null, new Vector2(120f, 0f)),
        ArrowButtonColors: new ButtonColorStyle(
            Default: new Color(1f, 1f, 1f, 0.7f),
            Hover: Color.white,
            Pressed: new Color(0.8f, 0.8f, 0.8f, 1f),
            Disabled: new Color(0.5f, 0.5f, 0.5f, 0.4f),
            Duration: 0.1f
        ),
        ArrowColliderSize: new Vector2(40f, 40f)
    );
}
