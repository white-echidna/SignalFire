using UnityEngine;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Represents the visual template of a slider.
/// </summary>
internal sealed record SliderStyle(
    GameObject? Prefab,
    Vector2 SlotOffset,
    int DefaultSteps
)
{
    /// <summary>
    /// The slider style with default values.
    /// </summary>
    public static readonly SliderStyle Default = new(
        Prefab: null,
        SlotOffset: new Vector2(-9f, 0f),
        DefaultSteps: 101
    );
}
