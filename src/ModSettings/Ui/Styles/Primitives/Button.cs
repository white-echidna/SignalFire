using UnityEngine;

namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents the color transition template of an NGUI <see cref="Il2Cpp.UIButtonColor"/>.
/// </summary>
internal readonly record struct ButtonColorStyle(
    Color DefaultColor,
    Color Hover,
    Color Pressed,
    Color DisabledColor,
    float Duration
)
{
    /// <summary>
    /// The default TLD button color transitions.
    /// </summary>
    public static readonly ButtonColorStyle Default = new(
        DefaultColor: new Color(1f, 1f, 1f, 0.7f),
        Hover: Color.white,
        Pressed: new Color(0.8f, 0.8f, 0.8f, 1f),
        DisabledColor: new Color(0.5f, 0.5f, 0.5f, 0.4f),
        Duration: 0.1f
    );

    /// <summary>
    /// Creates a button color style snapshot from an existing NGUI button.
    /// </summary>
    public static ButtonColorStyle From(Il2Cpp.UIButtonColor source) => new(
        DefaultColor: source.defaultColor,
        Hover: source.hover,
        Pressed: source.pressed,
        DisabledColor: source.disabledColor,
        Duration: source.duration
    );

    /// <summary>
    /// Applies this color transition style to a target NGUI button.
    /// </summary>
    public void ApplyTo(Il2Cpp.UIButtonColor target)
    {
        target.defaultColor = DefaultColor;
        target.hover = Hover;
        target.pressed = Pressed;
        target.disabledColor = DisabledColor;
        target.duration = Duration;
    }
}
