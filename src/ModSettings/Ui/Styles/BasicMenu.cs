using UnityEngine;

namespace ModSettings.Ui;

internal sealed record MenuItemPalette(
    Color Normal,
    Color Selected,
    Color Hover,
    Color Disabled
)
{
    public static readonly MenuItemPalette Default = new(
        Normal: Color.gray,
        Selected: Color.white,
        Hover: Color.white,
        Disabled: new Color(0.4f, 0.4f, 0.4f, 0.5f)
    );
}

internal sealed record BasicMenuStyle(
    GameObject? Prefab,
    MenuItemPalette Colors,
    LabelStyle? Title = null,
    LabelStyle? Subtitle = null,
    BackgroundStyle? Background = null,
    MouseButtonStyle? MouseButton = null
)
{
    public static readonly BasicMenuStyle Empty = new(null, MenuItemPalette.Default);
}
