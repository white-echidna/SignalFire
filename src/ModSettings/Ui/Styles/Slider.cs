using UnityEngine;

namespace ModSettings.Ui;

internal sealed record SliderStyle(
    GameObject? Prefab = null,
    float OffsetX = -9f
)
{
    public static readonly SliderStyle Empty = new();
}
