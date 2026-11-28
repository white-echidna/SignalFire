using System;
using System.Collections.Generic;

using UnityEngine;

namespace ModSettings.Ui;

internal sealed record BackgroundLayer(
    SpriteStyle Sprite,
    bool IsFullscreen,
    Vector2 CenterOffset = default
);

internal sealed record BackgroundStyle(
    IReadOnlyList<BackgroundLayer> Layers
)
{
    public static readonly BackgroundStyle Empty = new(Array.Empty<BackgroundLayer>());
}
