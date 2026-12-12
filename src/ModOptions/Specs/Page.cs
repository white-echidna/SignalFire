namespace ModOptions.Specs;

public readonly union MenuItemSpec(NavigationItemSpec, ActionItemSpec);

/// <summary>
/// Describes a navigation menu page containing a vertical list of <see cref="MenuItemSpec"/> items.
/// </summary>
public sealed record MenuPageSpec
{
    public required HeaderSpec Header
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Header));
            field = value;
        }
    }

    public required IReadOnlyList<MenuItemSpec> Items
    {
        get;
        init
        {
            UnionGuard.ThrowIfContainsDefault(value, nameof(Items));
            field = value;
        }
    }
}

public readonly union OptionSpec(
    SectionSpec,
    ComboBoxSpec,
    ToggleSpec,
    IntSliderSpec,
    FloatSliderSpec
);

/// <summary>
/// Describes a leaf options page containing list of <see cref="OptionSpec"/> items.
/// </summary>
public sealed record OptionsPageSpec
{
    public required HeaderSpec Header
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Header));
            field = value;
        }
    }

    public required IReadOnlyList<OptionSpec> Items
    {
        get;
        init
        {
            UnionGuard.ThrowIfContainsDefault(value, nameof(Items));
            field = value;
        }
    }

    public Action? OnConfirm { get; init; }
}
