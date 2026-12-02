using UnityEngine;

using ModSettings.Ui.Styles.Primitives;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Describes the visual template of a combo box.
/// </summary>
internal sealed record ComboBoxStyle(
    LabelStyle? Value,
    SpriteStyle? ArrowLeft,
    SpriteStyle? ArrowRight,
    ButtonColorStyle ArrowButtonColors,
    Vector2 ArrowColliderSize,
    Vector2 ArrowLeftOffset,
    Vector2 ArrowRightOffset
)
{
    /// <summary>
    /// The combo box style with default values.
    /// </summary>
    public static readonly ComboBoxStyle Default = new(
        Value: null,
        ArrowLeft: null,
        ArrowRight: null,
        ArrowButtonColors: ButtonColorStyle.Default,
        ArrowColliderSize: new Vector2(40f, 40f),
        ArrowLeftOffset: new Vector2(-120f, 0f),
        ArrowRightOffset: new Vector2(120f, 0f)
    );
}
