using UnityEngine;

namespace ModSettings.Ui.Styles;

/// <summary>
/// Holds the text colors applied to items of a basic menu.
/// </summary>
internal readonly record struct MenuItemPalette(
    Color Normal,
    Color Selected
)
{
    /// <summary>
    /// The default palette.
    /// </summary>
    public static readonly MenuItemPalette Default = new(
        Normal: new Color(0.4779f, 0.4779f, 0.4779f, 1f),
        Selected: new Color(0.9804f, 0.9804f, 0.9804f, 1f)
    );

    /// <summary>
    /// Creates a palette snapshot from an existing basic menu.
    /// </summary>
    public static MenuItemPalette From(Il2Cpp.BasicMenu source) => new(
        Normal: source.m_ButtonTextColor_Normal,
        Selected: source.m_ButtonTextColor_Selected
    );
}

/// <summary>
/// Represents the visual template of a basic menu.
/// </summary>
internal sealed record BasicMenuStyle(
    GameObject? Prefab,
    MenuItemPalette Colors
)
{
    /// <summary>
    /// The default basic menu style.
    /// </summary>
    public static readonly BasicMenuStyle Default = new(
        Prefab: null,
        Colors: MenuItemPalette.Default
    );

    /// <summary>
    /// Creates a basic menu style from a prefab and an optional basic menu component.
    /// </summary>
    public static BasicMenuStyle From(GameObject? prefab, Il2Cpp.BasicMenu? component = null)
    {
        Il2Cpp.BasicMenu? colorSource = null;
        if (component != null)
        {
            colorSource = component;
        }
        if (colorSource == null && prefab != null)
        {
            colorSource = prefab.GetComponent<Il2Cpp.BasicMenu>();
        }

        return new BasicMenuStyle(
            Prefab: prefab,
            Colors: colorSource != null
                ? MenuItemPalette.From(colorSource)
                : MenuItemPalette.Default
        );
    }
}
