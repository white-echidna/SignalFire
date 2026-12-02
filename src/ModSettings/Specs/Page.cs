namespace ModSettings.Specs;

public abstract record PageNode(
    string Id,
    string Title,
    string? Description = null
);

public sealed record MenuItemSpec(
    string Id,
    string Title,
    string? Description = null,
    string? SecondaryText = null,
    PageNode? TargetPage = null,
    Action? OnClick = null
);

public sealed record MenuPageSpec(
    string Id,
    string Title,
    IReadOnlyList<MenuItemSpec> Items,
    string? Description = null
) : PageNode(Id, Title, Description);

public sealed record SettingsPageSpec(
    string Id,
    string Title,
    string? Description = null,
    IReadOnlyList<SettingItemSpec>? Items = null,
    Action? OnConfirm = null
) : PageNode(Id, Title, Description);
