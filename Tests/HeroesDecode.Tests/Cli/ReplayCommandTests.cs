namespace HeroesDecode.Tests.Cli;

[TestClass]
public class ReplayCommandTests
{
    [TestMethod]
    [DataRow("-p")]
    [DataRow("--replay-path")]
    public async Task ReplayInfoTest(string pathOption)
    {
        CliResult result = await CliRunner.RunAsync(pathOption, TestFiles.AIReplay);

        Assert.AreEqual(0, result.ExitCode);
        Assert.AreEqual("Success", result.Lines[0]);
        Assert.Contains(" File Name: AIDragonShire1_75589.StormR", result.Lines);
        Assert.Contains(" Game Mode: Cooperative", result.Lines);
        Assert.Contains("       Map: Dragon Shire [DragonShire]", result.Lines);
        Assert.Contains("   Version: 2.47.0.75589", result.Lines);
        Assert.Contains("    Region: US", result.Lines);
        Assert.Contains(" Game Time: 00:13:46", result.Lines);
        Assert.Contains("  Ban Mode: NotUsingBans", result.Lines);
    }

    [TestMethod]
    public async Task TeamsAndPlayersTest()
    {
        CliResult result = await CliRunner.RunAsync("-p", TestFiles.AIReplay);

        Assert.Contains("Team Blue (Winner)", result.Lines);
        Assert.Contains("Team Red", result.Lines);
        Assert.Contains("Observers", result.Lines);
        Assert.Contains("(NONE)", result.Lines);

        // human player
        Assert.Contains("Player Level: 2331", result.Lines);
        Assert.Contains(" Player Toon: 1-Hero-1-1527252", result.Lines);
        Assert.Contains("   Hero Name: Qhira [HeroNexusHunter]", result.Lines);
        Assert.Contains("       Award: MVP", result.Lines);

        // computer player
        Assert.Contains("[-] Player 2", result.Lines);
        Assert.HasCount(10, result.Lines.Where(x => x.Contains("Hero Name: ")));
    }

    [TestMethod]
    public async Task ObserverTest()
    {
        CliResult result = await CliRunner.RunAsync("-p", TestFiles.ObserverReplay);

        string[] observerLines = [.. result.Lines.SkipWhile(x => x != "Observers")];

        Assert.Contains(" Player Toon: 1-Hero-1-1562780", observerLines);
        Assert.DoesNotContain("Hero Name: ", string.Join('\n', observerLines));
    }

    [TestMethod]
    public async Task ObserverInPartyTest()
    {
        CliResult result = await CliRunner.RunAsync("-p", TestFiles.ObserverPartyReplay);

        string[] observerPlayers = [.. result.Lines.SkipWhile(x => x != "Observers").Where(x => x.Contains("Player: "))];

        Assert.AreEqual(0, result.ExitCode, result.Error);
        Assert.IsNotEmpty(observerPlayers);

        // observers do not have a party icon
        Assert.IsTrue(observerPlayers.All(x => x.StartsWith("[-]", StringComparison.Ordinal)));
    }

    [TestMethod]
    public async Task TalentsAndStatsHiddenByDefaultTest()
    {
        CliResult result = await CliRunner.RunAsync("-p", TestFiles.AIReplay);

        Assert.DoesNotContain("Talents", result.Output);
        Assert.DoesNotContain("Statistics", result.Output);
    }

    [TestMethod]
    [DataRow("-t")]
    [DataRow("--show-player-talents")]
    public async Task ShowPlayerTalentsTest(string option)
    {
        CliResult result = await CliRunner.RunAsync("-p", TestFiles.AIReplay, option);

        Assert.Contains("  Level 1: NexusHunterFinishingTouch", result.Lines);
        Assert.Contains(" Level 13: NexusHunterTheHunted", result.Lines);
        Assert.Contains(" Level 20:", result.Lines);
        Assert.DoesNotContain("Statistics", result.Output);
    }

    [TestMethod]
    [DataRow("-s")]
    [DataRow("--show-player-stats")]
    public async Task ShowPlayerStatsTest(string option)
    {
        CliResult result = await CliRunner.RunAsync("-p", TestFiles.AIReplay, option);

        Assert.Contains("         Hero Damage: 53285", result.Lines);
        Assert.Contains("   Healing/Shielding: 8468", result.Lines);
        Assert.Contains("          Spent Dead: 00:00:21", result.Lines);
        Assert.Contains("        Regen Globes: 26", result.Lines);
        Assert.DoesNotContain("Talents", result.Output);
    }

    [TestMethod]
    public async Task ResultOnlyOverridesTalentsAndStatsTest()
    {
        CliResult result = await CliRunner.RunAsync("-p", TestFiles.AIReplay, "--result-only", "-t", "-s");

        Assert.AreEqual(0, result.ExitCode);
        Assert.AreEqual("Success [AIDragonShire1_75589.StormR] [2.47.0.75589]", result.Output.Trim());
    }

    [TestMethod]
    public async Task InvalidReplayTest()
    {
        using TempDirectory directory = new();
        string filePath = directory.CreateInvalidFile("invalid.StormReplay");

        CliResult result = await CliRunner.RunAsync("-p", filePath, "--result-only");

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("Exception [invalid.StormReplay] [0.0.0.0]", result.Output.Trim());
    }

    [TestMethod]
    public async Task DirectoryParsesReplaysRecursivelyTest()
    {
        using TempDirectory directory = new();
        directory.CopyFile(TestFiles.AIReplay, "first.StormReplay");
        directory.CopyFile(TestFiles.ObserverReplay, "nested", "second.StormReplay");
        directory.CopyFile(TestFiles.AIReplay, "ignored.txt");

        CliResult result = await CliRunner.RunAsync("-p", directory.FullPath, "--result-only");

        string[] results = [.. result.Lines.Where(x => x.Length > 0)];

        Assert.AreEqual(0, result.ExitCode);
        Assert.HasCount(2, results);
        Assert.Contains("Success [first.StormReplay] [2.47.0.75589]", results);
        Assert.Contains("TryMeMode [second.StormReplay] [2.55.17.98025]", results);
    }

    [TestMethod]
    public async Task DirectoryShowsPlayersAfterInvalidReplayTest()
    {
        using TempDirectory directory = new();

        // the enumeration order is not guaranteed, so have an invalid replay on both sides of the valid one
        directory.CreateInvalidFile("a.StormReplay");
        directory.CopyFile(TestFiles.AIReplay, "b.StormReplay");
        directory.CreateInvalidFile("c.StormReplay");

        CliResult result = await CliRunner.RunAsync("-p", directory.FullPath);

        Assert.AreEqual(1, result.ExitCode);
        Assert.HasCount(2, result.Lines.Where(x => x == "Exception"));
        Assert.HasCount(1, result.Lines.Where(x => x == "Team Blue (Winner)"));
        Assert.HasCount(10, result.Lines.Where(x => x.Contains("Hero Name: ")));
    }

    [TestMethod]
    public async Task LastParsesMostRecentReplayTest()
    {
        using TempDirectory directory = new();
        string older = directory.CopyFile(TestFiles.AIReplay, "z-older.StormReplay");
        string newer = directory.CopyFile(TestFiles.AIReplay, "a-newer.StormReplay");
        File.SetLastWriteTimeUtc(older, new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        File.SetLastWriteTimeUtc(newer, new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc));

        CliResult result = await CliRunner.RunAsync("-p", directory.GetPath("[last]"), "--result-only");

        Assert.AreEqual("Success [a-newer.StormReplay] [2.47.0.75589]", result.Output.Trim());
    }

    [TestMethod]
    [DataRow(new string[] { })]
    [DataRow(new[] { "get-json" })]
    public async Task LastInMissingDirectoryTest(string[] command)
    {
        using TempDirectory directory = new();

        CliResult result = await CliRunner.RunAsync([.. command, "-p", directory.GetPath("missing", "[last]")]);

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("No file or directory found.", result.Output.Trim());
        Assert.AreEqual(string.Empty, result.Error.Trim());
    }

    [TestMethod]
    [DataRow(new string[] { })]
    [DataRow(new[] { "get-json" })]
    public async Task DirectoryWithNoReplaysTest(string[] command)
    {
        using TempDirectory directory = new();
        directory.CopyFile(TestFiles.AIReplay, "nested", "ignored.txt");

        CliResult result = await CliRunner.RunAsync([.. command, "-p", directory.FullPath]);

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("No file found.", result.Output.Trim());
    }

    [TestMethod]
    public async Task LastWithNoReplaysTest()
    {
        using TempDirectory directory = new();

        CliResult result = await CliRunner.RunAsync("-p", directory.GetPath("[last]"));

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("No file found.", result.Output.Trim());
    }
}