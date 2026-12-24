namespace HeroesDecode.Tests.Cli;

[TestClass]
public class GetPregameJsonCommandTests
{
    [TestMethod]
    public async Task PregamePropertiesTest()
    {
        CliResult result = await CliRunner.RunAsync("get-pregame-json", "-p", TestFiles.CustomBattlelobby);

        Assert.AreEqual(0, result.ExitCode);

        JsonElement json = result.Json;
        JsonElement mapInfo = json.GetProperty("MapInfo");
        JsonElement teamBans = json.GetProperty("TeamBans");

        Assert.AreEqual(98348, json.GetProperty("ReplayBuild").GetInt32());
        Assert.AreEqual("custom", json.GetProperty("GameMode").GetString());
        Assert.AreEqual("BoE", mapInfo.GetProperty("MapLink").GetString());
        Assert.AreEqual("BattlefieldOfEternity", mapInfo.GetProperty("MapId").GetString());
        Assert.AreEqual("Battlefield of Eternity", mapInfo.GetProperty("MapTitle").GetString());
        Assert.AreEqual(258962, mapInfo.GetProperty("DocumentId").GetInt32());
        Assert.AreEqual(10, json.GetProperty("Players").GetArrayLength());
        Assert.AreEqual(3, json.GetProperty("Observers").GetArrayLength());
        Assert.AreSequenceEqual(["Chen", "Sylv", "Maie"], teamBans.GetProperty("blue").EnumerateArray().Select(x => x.GetString()));
        Assert.AreSequenceEqual(["HOGG", "Hanz", "Thra"], teamBans.GetProperty("red").EnumerateArray().Select(x => x.GetString()));
    }

    [TestMethod]
    [DataRow(false, false)]
    [DataRow(true, false)]
    [DataRow(false, true)]
    [DataRow(true, true)]
    public async Task LicenseOptionsTest(bool hasCatalog, bool hasPlayerLicenseIds)
    {
        List<string> args = ["get-pregame-json", "-p", TestFiles.CustomBattlelobby];

        if (hasCatalog)
            args.Add("--has-license-catalog");

        if (hasPlayerLicenseIds)
            args.Add("--has-player-license-ids");

        CliResult result = await CliRunner.RunAsync([.. args]);
        JsonElement json = result.Json;

        JsonValueKind catalogKind = json.GetProperty("LicenseIdCatalog").ValueKind;
        int licenseIdCount = json.GetProperty("Players").EnumerateArray()
            .Concat(json.GetProperty("Observers").EnumerateArray())
            .Sum(x => x.GetProperty("LicenseIds").GetArrayLength());

        Assert.AreEqual(hasCatalog ? JsonValueKind.Array : JsonValueKind.Null, catalogKind);
        Assert.AreEqual(hasPlayerLicenseIds, licenseIdCount > 0);
    }

    [TestMethod]
    public async Task NoJsonDisplayWithOutputDirectoryTest()
    {
        using TempDirectory directory = new();

        CliResult result = await CliRunner.RunAsync("get-pregame-json", "-p", TestFiles.CustomBattlelobby, "--no-json-display", "-o", directory.FullPath);

        string file = Assert.ContainsSingle(Directory.GetFiles(directory.FullPath));
        JsonElement fileJson = JsonSerializer.Deserialize<JsonElement>(await File.ReadAllTextAsync(file));

        Assert.AreEqual(string.Empty, result.Output.Trim());
        Assert.AreEqual("replay.server.Custom2_98348.json", Path.GetFileName(file));
        Assert.AreEqual(98348, fileJson.GetProperty("ReplayBuild").GetInt32());
    }

    [TestMethod]
    public async Task InvalidBattlelobbyTest()
    {
        using TempDirectory directory = new();
        string filePath = directory.CreateInvalidFile("replay.server.battlelobby");

        CliResult result = await CliRunner.RunAsync("get-pregame-json", "-p", filePath, "--no-json-display");

        Assert.AreEqual(1, result.ExitCode);
        Assert.AreEqual("Exception", result.Lines[0]);
    }
}