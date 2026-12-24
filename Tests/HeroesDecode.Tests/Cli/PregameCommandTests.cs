namespace HeroesDecode.Tests.Cli;

[TestClass]
public class PregameCommandTests
{
    [TestMethod]
    [DataRow("-p")]
    [DataRow("--battlelobby-path")]
    public async Task PregameInfoTest(string pathOption)
    {
        CliResult result = await CliRunner.RunAsync("pregame", pathOption, TestFiles.CustomBattlelobby);

        Assert.AreEqual(0, result.ExitCode);
        Assert.AreEqual("Success", result.Lines[0]);
        Assert.Contains(" Game Mode: Custom", result.Lines);
        Assert.ContainsSingle(result.Lines.Where(x => x.StartsWith("       Map: ", StringComparison.Ordinal)));
        Assert.Contains("     Build: 98348", result.Lines);
        Assert.Contains("     Lobby: TournamentDraft", result.Lines);
        Assert.Contains("  Ban Mode: ThreeBan", result.Lines);
    }

    [TestMethod]
    public async Task TeamBansTest()
    {
        CliResult result = await CliRunner.RunAsync("pregame", "-p", TestFiles.CustomBattlelobby);

        string[] blueBans = [.. result.Lines.SkipWhile(x => x != "Team Blue Bans:").Skip(1).Take(3)];
        string[] redBans = [.. result.Lines.SkipWhile(x => x != "Team Red Bans:").Skip(1).Take(3)];

        Assert.AreSequenceEqual(["     Ban 1: Chen", "     Ban 2: Sylv", "     Ban 3: Maie"], blueBans);
        Assert.AreSequenceEqual(["     Ban 1: HOGG", "     Ban 2: Hanz", "     Ban 3: Thra"], redBans);
    }

    [TestMethod]
    public async Task CustomGamePlayersAreOnUnknownTeamTest()
    {
        CliResult result = await CliRunner.RunAsync("pregame", "-p", TestFiles.CustomBattlelobby);

        string[] players = [.. result.Lines.SkipWhile(x => x != "Unknown").TakeWhile(x => x != "Observers")];
        string[] observers = [.. result.Lines.SkipWhile(x => x != "Observers")];

        Assert.DoesNotContain("Team Blue", result.Lines);
        Assert.HasCount(10, players.Where(x => x.Contains("Player Toon: ")));
        Assert.HasCount(3, observers.Where(x => x.Contains("Player Toon: ")));
        Assert.IsEmpty(observers.Where(x => x.Contains("Hero Level: ")));
    }

    [TestMethod]
    public async Task NormalGamePlayersAreSplitIntoTeamsTest()
    {
        CliResult result = await CliRunner.RunAsync("pregame", "-p", TestFiles.AramBattlelobby);

        string[] blueTeam = [.. result.Lines.SkipWhile(x => x != "Team Blue").TakeWhile(x => x != "Team Red")];
        string[] redTeam = [.. result.Lines.SkipWhile(x => x != "Team Red").TakeWhile(x => x != "Observers")];

        Assert.DoesNotContain("Bans:", result.Output);
        Assert.HasCount(5, blueTeam.Where(x => x.Contains("Player Toon: ")));
        Assert.HasCount(5, redTeam.Where(x => x.Contains("Player Toon: ")));

        // two players in the same party share the purple icon, the others have no party
        Assert.HasCount(2, blueTeam.Where(x => x.StartsWith("[0]", StringComparison.Ordinal)));
        Assert.HasCount(3, blueTeam.Where(x => x.StartsWith("[-]", StringComparison.Ordinal)));
    }

    [TestMethod]
    public async Task DirectoryUsesServerBattlelobbyFileTest()
    {
        using TempDirectory directory = new();
        directory.CopyFile(TestFiles.CustomBattlelobby, "replay.server.battlelobby");
        directory.CopyFile(TestFiles.AramBattlelobby, "other.battlelobby");

        CliResult result = await CliRunner.RunAsync("pregame", "-p", directory.FullPath);

        Assert.HasCount(1, result.Lines.Where(x => x == "Success"));
        Assert.Contains("     Build: 98348", result.Lines);
    }

    [TestMethod]
    [DataRow("pregame")]
    [DataRow("get-pregame-json")]
    public async Task DirectoryWithoutServerBattlelobbyFileTest(string command)
    {
        using TempDirectory directory = new();
        directory.CopyFile(TestFiles.AramBattlelobby, "other.battlelobby");

        CliResult result = await CliRunner.RunAsync(command, "-p", directory.FullPath);

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("No file found.", result.Output.Trim());
    }

    [TestMethod]
    public async Task InvalidBattlelobbyTest()
    {
        using TempDirectory directory = new();
        string filePath = directory.CreateInvalidFile("replay.server.battlelobby");

        CliResult result = await CliRunner.RunAsync("pregame", "-p", filePath);

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("Exception", result.Lines[0]);
        Assert.DoesNotContain("Game Mode: ", result.Output);
    }
}