using UnityEngine;

namespace ModSettings.Ui.Styles.Primitives;

/// <summary>
/// Represents the color transition template of an NGUI <see cref="Il2Cpp.UIButtonColor"/>.
/// </summary>
internal readonly record struct ButtonColorStyle(
    Color Default,
    // Color to apply on hover event.
    Color Hover,
    // Color to apply on the pressed event.
    Color Pressed,
    // Color that will be applied when the button is disabled.
    Color Disabled,
    // Duration of the tween process.
    float Duration
)
{
    /// <summary>
    /// Creates a button color style snapshot from an existing NGUI button.
    /// </summary>
    public static ButtonColorStyle From(Il2Cpp.UIButtonColor source) => new(
        Default: source.defaultColor,
        Hover: source.hover,
        Pressed: source.pressed,
        Disabled: source.disabledColor,
        Duration: source.duration
    );

    /// <summary>
    /// Applies this color transition style to a target NGUI button.
    /// </summary>
    public void ApplyTo(Il2Cpp.UIButtonColor target)
    {
        target.hover = Hover;
        target.pressed = Pressed;
        target.disabledColor = Disabled;
        target.duration = Duration;
        // Set defaultColor last because its setter triggers an update of widget color.
        target.defaultColor = Default;
    }
}
