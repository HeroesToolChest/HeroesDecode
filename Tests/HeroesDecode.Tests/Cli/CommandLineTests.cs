namespace HeroesDecode.Tests.Cli;

[TestClass]
public class CommandLineTests
{
    [TestMethod]
    public async Task RootHelpTest()
    {
        CliResult result = await CliRunner.RunAsync("--help");

        Assert.AreEqual(0, result.ExitCode);

        foreach (string expected in new[] { "--replay-path", "--result-only", "--show-player-talents", "--show-player-stats", "pregame", "get-json", "get-pregame-json" })
            Assert.Contains(expected, result.Output);
    }

    [TestMethod]
    [DataRow("pregame", new[] { "--battlelobby-path" })]
    [DataRow("get-json", new[] { "--replay-path", "--parse-message-events", "--parse-tracker-events", "--parse-tracker-unit-events", "--parse-game-events", "--keep-game-events", "--has-tracker-events", "--has-game-events", "--has-license-catalog", "--has-player-license-ids", "--has-player-ability-commands", "--include-all-message-events", "--no-json-display", "--output-directory" })]
    [DataRow("get-pregame-json", new[] { "--battlelobby-path", "--has-license-catalog", "--has-player-license-ids", "--no-json-display", "--output-directory" })]
    public async Task CommandHelpTest(string command, string[] expectedOptions)
    {
        CliResult result = await CliRunner.RunAsync(command, "--help");

        Assert.AreEqual(0, result.ExitCode);

        foreach (string expected in expectedOptions)
            Assert.Contains(expected, result.Output);
    }

    [TestMethod]
    [DataRow(new string[] { }, "--replay-path")]
    [DataRow(new[] { "get-json" }, "--replay-path")]
    [DataRow(new[] { "pregame" }, "--battlelobby-path")]
    [DataRow(new[] { "get-pregame-json" }, "--battlelobby-path")]
    public async Task MissingRequiredPathTest(string[] args, string missingOption)
    {
        CliResult result = await CliRunner.RunAsync(args);

        Assert.AreEqual(1, result.ExitCode);
        Assert.Contains(missingOption, result.Error);
    }

    [TestMethod]
    [DataRow(new string[] { })]
    [DataRow(new[] { "get-json" })]
    public async Task UnusualGameIsNotFailureTest(string[] command)
    {
        // the replay is parsed, but has a status of TryMeMode
        CliResult result = await CliRunner.RunAsync([.. command, "-p", TestFiles.ObserverReplay]);

        Assert.AreEqual("TryMeMode", result.Lines[0]);
        Assert.AreEqual(0, result.ExitCode);
    }

    [TestMethod]
    public async Task UnknownOptionTest()
    {
        CliResult result = await CliRunner.RunAsync("-p", TestFiles.AIReplay, "--not-an-option");

        Assert.AreEqual(1, result.ExitCode);
        Assert.Contains("--not-an-option", result.Error);
    }

    [TestMethod]
    [DataRow(new string[] { })]
    [DataRow(new[] { "get-json" })]
    [DataRow(new[] { "pregame" })]
    [DataRow(new[] { "get-pregame-json" })]
    public async Task PathDoesNotExistTest(string[] command)
    {
        using TempDirectory directory = new();

        CliResult result = await CliRunner.RunAsync([.. command, "-p", directory.GetPath("missing")]);

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("No file or directory found.", result.Output.Trim());
    }
}