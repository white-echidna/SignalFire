using System;
using System.Collections.Generic;

using ModSettings.Specs;

namespace ModSettings.Options;

public static class MenuRegistry
{
    private static readonly List<RegisteredModEntry> Entries = [];

    internal sealed record RegisteredModEntry(PageNode RootPage, string? Version);

    public static void Register(PageNode rootPage, string? version = null)
    {
        ArgumentNullException.ThrowIfNull(rootPage);

        Entries.RemoveAll(e => e.RootPage.Id == rootPage.Id);
        Entries.Add(new RegisteredModEntry(rootPage, version));
    }

    internal static bool HasEntries()
    {
        return Entries.Count > 0;
    }

    internal static MenuPageSpec BuildRootSpec()
    {
        var items = new List<MenuItemSpec>();

        for (int i = 0; i < Entries.Count; i++)
        {
            var entry = Entries[i];
            items.Add(new MenuItemSpec(
                Id: entry.RootPage.Id,
                Title: entry.RootPage.Title,
                Description: entry.RootPage.Description,
                SecondaryText: entry.Version,
                TargetPage: entry.RootPage
            ));
        }

        return new MenuPageSpec(
            Id: "mods_root",
            Title: "Модификации",
            Items: items,
            Description: "Настройки установленных модификаций."
        );
    }
}
