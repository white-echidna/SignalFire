using ModOptions.Specs;

namespace ModOptions.Internal;

/// <summary>
/// Accumulates mod option registrations during startup.
/// </summary>
internal sealed class Registry(bool sortRootItems = Registry.DefaultSortRootItems)
{
#if DEBUG
    private const bool DefaultSortRootItems = false;
#else
    private const bool DefaultSortRootItems = true;
#endif

    private readonly bool _sortRootItems = sortRootItems;
    private readonly List<EntrySpec> _entries = [];

    public void Add(EntrySpec entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        _entries.Add(entry);
    }

    public void Add(PageSpec page, string? secondaryText = null)
    {
        UnionGuard.ThrowIfDefault(page);

        Add(new EntrySpec
        {
            RootItem = new NavigationItemSpec()
            {
                TargetPage = page.Header().Id,
                SecondaryText = secondaryText,
            },
            Pages = [page],
        });
    }
}
