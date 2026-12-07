namespace ChummerGen.Tests;

internal static class LegacySaveFixtures
{
    public static string StreetSamurai => Example("Street Samurai");

    public static string Example(string name) => Find("examples", $"{name}.chum");

    public static string WarformCheetahs =>
        Find("Horizon Adventures", "Columbian Subterfuge", "Warform Cheetahs.chum");

    private static string Find(params string[] parts)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "ChummerGenSR4.sln")))
                return Path.Combine([directory.FullName, "bin", "saves", .. parts]);
        }

        throw new DirectoryNotFoundException("Repository root containing ChummerGenSR4.sln could not be located.");
    }
}
