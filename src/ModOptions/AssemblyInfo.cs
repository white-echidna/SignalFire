using MelonLoader;

[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonAdditionalDependencies("Almanac.Ui")]

[assembly: MelonInfo(
    typeof(ModOptions.ModOptions),
    ModOptions.AssemblyInfo.Name,
    ModOptions.AssemblyInfo.Version,
    ModOptions.AssemblyInfo.Author
)]

namespace ModOptions;

public static class AssemblyInfo
{
    public const string Name = "ModOptions";
    public const string Version = "0.2.0";
    public const string Author = "white-echidna";
}
