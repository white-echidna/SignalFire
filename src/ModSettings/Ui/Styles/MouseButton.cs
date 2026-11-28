using UnityEngine;

namespace ModSettings.Ui;

internal sealed record MouseButtonStyle(
    GameObject? Prefab = null
)
{
    public static readonly MouseButtonStyle Empty = new();
}
