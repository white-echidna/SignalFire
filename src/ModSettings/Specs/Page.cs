namespace ModSettings.Specs;

public abstract record PageSpec
{
    public string Id { get; }
    public string Title { get; }
    public string? Description { get; }

    protected PageSpec(string id, string title, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Page id cannot be null or whitespace.", nameof(id));
        }

        ArgumentNullException.ThrowIfNull(title);

        Id = id;
        Title = title;
        Description = description;
    }
}

public sealed record MenuItemSpec
{
    public string Id { get; }
    public string Title { get; }
    public string? Description { get; }
    public string? SecondaryText { get; }
    public PageSpec? TargetPage { get; }
    public Action? OnClick { get; }

    public MenuItemSpec(
        string id,
        string title,
        string? description = null,
        string? secondaryText = null,
        PageSpec? targetPage = null,
        Action? onClick = null
    )
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Menu item id cannot be null or whitespace.", nameof(id));
        }

        ArgumentNullException.ThrowIfNull(title);

        if (targetPage is null && onClick is null)
        {
            throw new ArgumentException("MenuItemSpec must specify TargetPage, OnClick, or both.");
        }

        Id = id;
        Title = title;
        Description = description;
        SecondaryText = secondaryText;
        TargetPage = targetPage;
        OnClick = onClick;
    }

    public static MenuItemSpec SubPage(
        string id,
        string title,
        PageSpec targetPage,
        string? description = null,
        string? secondaryText = null
    )
    {
        ArgumentNullException.ThrowIfNull(targetPage);

        return new MenuItemSpec(
            id: id,
            title: title,
            description: description,
            secondaryText: secondaryText,
            targetPage: targetPage
        );
    }

    public static MenuItemSpec Action(
        string id,
        string title,
        Action onClick,
        string? description = null,
        string? secondaryText = null
    )
    {
        ArgumentNullException.ThrowIfNull(onClick);

        return new MenuItemSpec(
            id: id,
            title: title,
            description: description,
            secondaryText: secondaryText,
            onClick: onClick
        );
    }
}

public sealed record NavigationPageSpec : PageSpec
{
    public IReadOnlyList<MenuItemSpec> Items { get; }

    public NavigationPageSpec(
        string id,
        string title,
        IReadOnlyList<MenuItemSpec> items,
        string? description = null
    ) : base(id, title, description)
    {
        ArgumentNullException.ThrowIfNull(items);
        Items = items;
    }
}

public sealed record SettingsPageSpec : PageSpec
{
    public IReadOnlyList<SettingItemSpec> Items { get; }
    public Action? OnConfirm { get; }

    public SettingsPageSpec(
        string id,
        string title,
        IReadOnlyList<SettingItemSpec> items,
        string? description = null,
        Action? onConfirm = null
    ) : base(id, title, description)
    {
        ArgumentNullException.ThrowIfNull(items);
        Items = items;
        OnConfirm = onConfirm;
    }
}
