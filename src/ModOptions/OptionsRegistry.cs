using ModOptions.Specs;

namespace ModOptions;

public static class OptionsRegistry
{
    private static readonly object _lock = new();
    private static readonly Internal.Registry _registry = new();

    public static void Register(EntrySpec entry)
    {
        lock (_lock)
        {
            _registry.Add(entry);
        }
    }

    public static void Register(PageSpec page, string? secondaryText = null)
    {
        lock (_lock)
        {
            _registry.Add(page, secondaryText);
        }
    }
}
