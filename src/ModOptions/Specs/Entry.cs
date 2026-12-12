namespace ModOptions.Specs;

public readonly union PageSpec(MenuPageSpec, OptionsPageSpec)
{
    public HeaderSpec Header() =>
        this switch
        {
            MenuPageSpec spec => spec.Header,
            OptionsPageSpec spec => spec.Header,
        };
}

/// <summary>
/// Describes a root menu entry and all pages registered together.
/// </summary>
public sealed record EntrySpec
{
    public required MenuItemSpec RootItem
    {
        get;
        init
        {
            UnionGuard.ThrowIfDefault(value, nameof(RootItem));
            field = value;
        }
    }

    public required IReadOnlyList<PageSpec> Pages
    {
        get;
        init
        {
            UnionGuard.ThrowIfContainsDefault(value, nameof(Pages));
            field = value;
        }
    }
}
