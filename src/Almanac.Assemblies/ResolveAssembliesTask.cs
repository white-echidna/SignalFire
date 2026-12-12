using Microsoft.Build.Framework;

namespace Almanac.Assemblies;

public sealed class ResolveAssembliesTask : Microsoft.Build.Utilities.Task
{
    private static readonly string[] MelonLoaderDlls =
    [
        "MelonLoader.dll",
        "0Harmony.dll",
        "Il2CppInterop.Runtime.dll",
        "Il2CppInterop.Common.dll",
        "AssetRipper.Primitives.dll",
        "UnityEngine.Il2CppAssetBundleManager.dll",
        "UnityEngine.Il2CppImageConversionManager.dll",
    ];

    [Required]
    public string RepositoryRoot { get; set; } = string.Empty;

    [Output]
    public string[] ReferenceAssemblies { get; private set; } = [];

    public override bool Execute()
    {
        string gameDir = GameDirectory.Resolve(RepositoryRoot);

        string melonNet6Dir = Path.Combine(gameDir, "MelonLoader", "net6");
        if (!Directory.Exists(melonNet6Dir))
        {
            Log.LogError(
                "Directory '{0}' was not found. Set the '{1}' environment variable and make sure MelonLoader is installed.",
                melonNet6Dir,
                GameDirectory.EnvironmentVariable
            );

            return false;
        }

        string il2cppDir = Path.Combine(gameDir, "MelonLoader", "Il2CppAssemblies");
        if (!Directory.Exists(il2cppDir))
        {
            Log.LogError(
                "Directory '{0}' was not found. Launch the game with MelonLoader at least once to generate Il2CppAssemblies.",
                il2cppDir
           );

            return false;
        }

        List<string> references = [.. Directory.EnumerateFiles(il2cppDir, "*.dll")];
        if (references.Count == 0)
        {
            Log.LogError(
                "Directory '{0}' contains no assemblies. Launch the game with MelonLoader at least once to generate Il2CppAssemblies.",
                il2cppDir
            );

            return false;
        }

        foreach (string fileName in MelonLoaderDlls)
        {
            string dllPath = Path.Combine(melonNet6Dir, fileName);
            if (!File.Exists(dllPath))
            {
                Log.LogError(
                    "File '{0}' was not found. Make sure MelonLoader is installed correctly.",
                    dllPath
                );

                return false;
            }

            references.Add(dllPath);
        }

        ReferenceAssemblies = [.. references];
        return true;
    }
}
