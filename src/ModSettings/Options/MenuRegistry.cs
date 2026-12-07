using ModSettings.Specs;

namespace ModSettings.Options;

public static class MenuRegistry
{
    public const string RootPageId = "mods_root";

    internal const string RootTitle = "ГРАФИКА";
    internal const string RootDescription = "Settings for installed modifications.";

    private sealed record RegisteredModEntry(PageSpec RootPage, string? Version);

    private static readonly object _lock = new();
    private static readonly List<RegisteredModEntry> _entries = [];

    public static void Register(PageSpec rootPage, string? version = null)
    {
        ArgumentNullException.ThrowIfNull(rootPage);

        lock (_lock)
        {
            _entries.RemoveAll(e => e.RootPage.Id == rootPage.Id);
            _entries.Add(new RegisteredModEntry(rootPage, version));
        }
    }

    internal static bool HasEntries()
    {
        lock (_lock)
        {
            return _entries.Count > 0;
        }
    }

    internal static NavigationPageSpec BuildRootSpec()
    {
        List<MenuItemSpec> items;

        lock (_lock)
        {
            items = [with(_entries.Count)];

            for (int i = 0; i < _entries.Count; i++)
            {
                RegisteredModEntry entry = _entries[i];
                items.Add(MenuItemSpec.SubPage(
                    id: entry.RootPage.Id,
                    title: entry.RootPage.Title,
                    targetPage: entry.RootPage,
                    description: entry.RootPage.Description,
                    secondaryText: entry.Version
                ));
            }
        }

        return new NavigationPageSpec(
            id: RootPageId,
            title: RootTitle,
            items: items,
            description: RootDescription
        );
    }
}
