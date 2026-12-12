using ModOptions.Specs;

namespace ModOptions.Internal;

/// <summary>
/// Defines the root navigation page.
/// </summary>
internal static class RootPage
{
    public static MenuPageSpec Spec() => new()
    {
        Header = new()
        {
            Id = "mod_options_root",
            Title = "Modifications",
            Description = "Settings for installed modifications.",
        },
        Items = [],
    };
}
