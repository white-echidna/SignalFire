using MelonLoader;

[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonInfo(
    typeof(SignalFire.Client.SignalFire),
    SignalFire.Client.BuildInfo.Name,
    SignalFire.Client.BuildInfo.Version,
    SignalFire.Client.BuildInfo.Author
)]

namespace SignalFire.Client;

public sealed class SignalFire : MelonMod
{
    public static SignalFire Instance { get; private set; } = null!;

    public override void OnInitializeMelon()
    {
        Instance = this;
    }

    public override void OnLateInitializeMelon()
    {
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
    }

    public override void OnSceneWasInitialized(int buildIndex, string sceneName)
    {
    }

    public override void OnUpdate()
    {
    }

    public override void OnApplicationQuit()
    {
    }
}
