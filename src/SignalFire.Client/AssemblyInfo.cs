
[assembly: MelonLoader.MelonGame("Hinterland", "TheLongDark")]

[assembly: MelonLoader.MelonInfo(
    typeof(SignalFire.Client.SignalFire),
    SignalFire.Client.AssemblyInfo.Name,
    SignalFire.Client.AssemblyInfo.Version,
    SignalFire.Client.AssemblyInfo.Author
)]

namespace SignalFire.Client;

public static class AssemblyInfo
{
    public const string Name = "SignalFire";
    public const string Version = "0.1.0";
    public const string Author = "white-echidna";
}
