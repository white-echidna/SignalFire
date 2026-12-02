using ModSettings.Specs;

namespace ModSettings.Options;

public static class MenuRegistry
{
    private static readonly object _lock = new();
    private static readonly List<RegisteredModEntry> Entries = [];

    public const string RootPageId = "mods_root";

    private const string RootTitle = "ГРАФИКА";
    private const string RootDescription = "Settings for installed modifications.";

    internal sealed record RegisteredModEntry(PageNode RootPage, string? Version);

    public static void Register(PageNode rootPage, string? version = null)
    {
        ArgumentNullException.ThrowIfNull(rootPage);

        lock (_lock)
        {
            Entries.RemoveAll(e => e.RootPage.Id == rootPage.Id);
            Entries.Add(new RegisteredModEntry(rootPage, version));
        }
    }

    internal static bool HasEntries()
    {
        lock (_lock)
        {
            return Entries.Count > 0;
        }
    }

    internal static MenuPageSpec BuildRootSpec()
    {
        var items = new List<MenuItemSpec>();

        lock (_lock)
        {
            var snapshot = new List<RegisteredModEntry>(Entries);

            for (int i = 0; i < snapshot.Count; i++)
            {
                var entry = snapshot[i];
                items.Add(new MenuItemSpec(
                    Id: entry.RootPage.Id,
                    Title: entry.RootPage.Title,
                    Description: entry.RootPage.Description,
                    SecondaryText: entry.Version,
                    TargetPage: entry.RootPage
                ));
            }
        }

        return new MenuPageSpec(
            Id: RootPageId,
            Title: RootTitle,
            Items: items,
            Description: RootDescription
        );
    }
}
