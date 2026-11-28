using UnityEngine;

namespace ModSettings.Ui;

internal sealed record ScrollbarStyle(
    GameObject? Prefab = null
)
{
    public static readonly ScrollbarStyle Empty = new();
}
