using MelonLoader;

[assembly: MelonGame("Hinterland", "TheLongDark")]

[assembly: MelonInfo(
    typeof(Almanac.Ui.AlmanacUi),
    Almanac.Ui.AssemblyInfo.Name,
    Almanac.Ui.AssemblyInfo.Version,
    Almanac.Ui.AssemblyInfo.Author
)]

namespace Almanac.Ui;

public static class AssemblyInfo
{
    public const string Name = "Almanac.Ui";
    public const string Version = "0.3.0";
    public const string Author = "white-echidna";
}

/// <summary>
/// MelonLoader entry point for the Almanac.Ui native interface framework.
/// </summary>
internal sealed class AlmanacUi : MelonMod;
