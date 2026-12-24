namespace HeroesDecode.Tests.Cli;

[TestClass]
public class GetJsonCommandTests
{
    [TestMethod]
    public async Task ReplayPropertiesTest()
    {
        CliResult result = await CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay);

        Assert.AreEqual(0, result.ExitCode);

        JsonElement json = result.Json;

        Assert.AreEqual("2.47.0.75589", json.GetProperty("Version").GetString());
        Assert.AreEqual("DragonShire", json.GetProperty("MapInfo").GetProperty("MapId").GetString());
        Assert.AreEqual(248, json.GetProperty("MapInfo").GetProperty("MapSize").GetProperty("X").GetInt32());
        Assert.IsTrue(json.GetProperty("HasAI").GetBoolean());
        Assert.AreEqual(10, json.GetProperty("Players").GetArrayLength());

        // enums are camel case strings
        Assert.AreEqual("cooperative", json.GetProperty("GameMode").GetString());
        Assert.AreEqual("blue", json.GetProperty("WinningTeam").GetString());
    }

    [TestMethod]
    public async Task OptionalDataIsExcludedByDefaultTest()
    {
        CliResult result = await CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay);
        JsonElement json = result.Json;

        Assert.AreEqual(0, json.GetProperty("TrackerEvents").GetArrayLength());
        Assert.AreEqual(0, json.GetProperty("GameEvents").GetArrayLength());
        Assert.AreEqual(0, json.GetProperty("Messages").GetArrayLength());
        Assert.AreEqual(JsonValueKind.Null, json.GetProperty("LicenseIdCatalog").ValueKind);
        Assert.AreEqual(0, GetPlayerItemCount(json, "LicenseIds"));
        Assert.AreEqual(0, GetPlayerItemCount(json, "AbilityCommands"));
    }

    [TestMethod]
    [DataRow("--has-tracker-events", "TrackerEvents")]
    [DataRow("--has-game-events", "GameEvents")]
    [DataRow("--has-license-catalog", "LicenseIdCatalog")]
    [DataRow("--include-all-message-events", "Messages")]
    public async Task IncludeReplayDataTest(string option, string property)
    {
        CliResult result = await CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay, option);

        Assert.IsGreaterThan(0, result.Json.GetProperty(property).GetArrayLength());
    }

    [TestMethod]
    [DataRow("--has-player-license-ids", "LicenseIds")]
    [DataRow("--has-player-ability-commands", "AbilityCommands")]
    public async Task IncludePlayerDataTest(string option, string property)
    {
        CliResult result = await CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay, option);
        JsonElement json = result.Json;

        Assert.IsGreaterThan(0, GetPlayerItemCount(json, property));

        // the catalog is needed to get the player license ids, but should only be shown when asked for
        Assert.AreEqual(JsonValueKind.Null, json.GetProperty("LicenseIdCatalog").ValueKind);
    }

    [TestMethod]
    [DataRow("--has-game-events", "--keep-game-events", "GameEvents")]
    [DataRow("--has-game-events", "--parse-game-events", "GameEvents")]
    [DataRow("--has-tracker-events", "--parse-tracker-events", "TrackerEvents")]
    [DataRow("--include-all-message-events", "--parse-message-events", "Messages")]
    public async Task DisabledParsingTest(string includeOption, string parseOption, string property)
    {
        CliResult result = await CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay, includeOption, parseOption, "false");

        Assert.AreEqual(0, result.Json.GetProperty(property).GetArrayLength());
    }

    [TestMethod]
    public async Task DisabledTrackerUnitEventsTest()
    {
        Task<CliResult> allEvents = CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay, "--has-tracker-events");
        Task<CliResult> noUnitEvents = CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay, "--has-tracker-events", "--parse-tracker-unit-events", "false");

        int allCount = (await allEvents).Json.GetProperty("TrackerEvents").GetArrayLength();
        int noUnitCount = (await noUnitEvents).Json.GetProperty("TrackerEvents").GetArrayLength();

        Assert.IsGreaterThan(0, noUnitCount);
        Assert.IsLessThan(allCount, noUnitCount);
    }

    [TestMethod]
    public async Task ChatMessagesAndObserversTest()
    {
        CliResult result = await CliRunner.RunAsync("get-json", "-p", TestFiles.ObserverReplay);
        JsonElement[] messages = [.. GetReplayJson(result).GetProperty("Messages").EnumerateArray()];

        Assert.HasCount(3, messages);
        Assert.IsTrue(messages.All(x => x.GetProperty("MessageEventType").GetString() == "sChatMessage"));
        Assert.AreEqual("1-Hero-1-1527252", messages[0].GetProperty("PlayerSender").GetString());
        Assert.EndsWith("type something in chat", messages[0].GetProperty("Message").GetString());
        Assert.AreEqual(1, GetReplayJson(result).GetProperty("Observers").GetArrayLength());
    }

    [TestMethod]
    [DataRow("-o")]
    [DataRow("--output-directory")]
    public async Task OutputDirectoryTest(string option)
    {
        using TempDirectory directory = new();
        string outputDirectory = directory.GetPath("new", "output");

        CliResult result = await CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay, option, outputDirectory);

        string file = Assert.ContainsSingle(Directory.GetFiles(outputDirectory));
        JsonElement fileJson = JsonSerializer.Deserialize<JsonElement>(await File.ReadAllTextAsync(file));

        Assert.AreEqual("AIDragonShire1_75589.json", Path.GetFileName(file));
        Assert.AreEqual("2.47.0.75589", fileJson.GetProperty("Version").GetString());
        Assert.AreEqual("2.47.0.75589", result.Json.GetProperty("Version").GetString());
    }

    [TestMethod]
    public async Task NoJsonDisplayTest()
    {
        using TempDirectory directory = new();

        CliResult result = await CliRunner.RunAsync("get-json", "-p", TestFiles.AIReplay, "--no-json-display", "-o", directory.FullPath);

        Assert.AreEqual(0, result.ExitCode);
        Assert.AreEqual(string.Empty, result.Output.Trim());
        Assert.IsTrue(File.Exists(directory.GetPath("AIDragonShire1_75589.json")));
    }

    [TestMethod]
    public async Task InvalidReplayTest()
    {
        using TempDirectory directory = new();
        string filePath = directory.CreateInvalidFile("invalid.StormReplay");

        CliResult result = await CliRunner.RunAsync("get-json", "-p", filePath, "--no-json-display");

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("Exception", result.Lines[0]);
    }

    // a result other than success is written before the json
    private static JsonElement GetReplayJson(CliResult result)
    {
        return JsonSerializer.Deserialize<JsonElement>(result.Output[result.Output.IndexOf('{')..]);
    }

    private static int GetPlayerItemCount(JsonElement json, string property)
    {
        return json.GetProperty("Players").EnumerateArray().Sum(x => x.GetProperty(property).GetArrayLength());
    }
}