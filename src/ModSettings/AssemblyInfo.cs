
[assembly: MelonLoader.MelonGame("Hinterland", "TheLongDark")]

[assembly: MelonLoader.MelonInfo(
    typeof(ModSettings.ModSettings),
    ModSettings.AssemblyInfo.Name,
    ModSettings.AssemblyInfo.Version,
    ModSettings.AssemblyInfo.Author
)]

namespace ModSettings;

public static class AssemblyInfo
{
    public const string Name = "ModSettings";
    public const string Version = "0.1.0";
    public const string Author = "white-echidna";
}
