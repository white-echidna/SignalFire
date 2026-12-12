using dotenv.net;

namespace Almanac.Assemblies;

internal static class GameDirectory
{
    private static string Default => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
        "Steam", "steamapps", "common", "TheLongDark"
    );

    public const string EnvironmentVariable = "TLD_GAME_DIR";

    public static string Resolve(string repositoryRoot)
    {
        string? fromProcessEnv = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(fromProcessEnv))
        {
            return Path.GetFullPath(fromProcessEnv!.Trim());
        }

        IDictionary<string, string> dotEnv = DotEnv.Fluent()
            .WithoutExceptions()
            .WithEnvFiles(
                Path.Combine(repositoryRoot, ".env"),
                Path.Combine(repositoryRoot, ".env.local"))
            .WithTrimValues()
            .Read();

        if (dotEnv.TryGetValue(EnvironmentVariable, out string fromDotEnv)
            && !string.IsNullOrWhiteSpace(fromDotEnv))
        {
            return Path.IsPathRooted(fromDotEnv)
                ? Path.GetFullPath(fromDotEnv)
                : Path.GetFullPath(Path.Combine(repositoryRoot, fromDotEnv));
        }

        return Default;
    }
}
