namespace HeroesDecode.Tests.Extensions;

[TestClass]
public class StormReplayExtensionsTests
{
    private readonly StormReplay _replay = StormReplay.Parse(TestFiles.AIReplay, new ParseOptions()
    {
        AllowPTR = true,
        ShouldParseGameEvents = true,
        ShouldKeepGameEvents = true,
        ShouldParseTrackerEvents = true,
        ShouldParseMessageEvents = true,
        ShouldParseLicenseCatalog = true,
    }).Replay;

    [TestMethod]
    public void ReplayPropertiesTest()
    {
        DecodeReplay result = _replay.ToDecodeReplay();

        Assert.AreEqual("2.47.0.75589", result.Version);
        Assert.AreEqual(_replay.Timestamp, result.Timestamp);
        Assert.AreEqual(_replay.ReplayLength, result.ReplayLength);
        Assert.AreEqual(_replay.RandomValue, result.RandomValue);
        Assert.AreEqual("1-Hero-1-1527252", result.ReplayOwner);
        Assert.AreEqual(StormGameMode.Cooperative, result.GameMode);
        Assert.AreEqual(StormTeam.Blue, result.WinningTeam);
        Assert.AreEqual("Dragon Shire", result.MapInfo.MapName);
        Assert.AreEqual("DragonShire", result.MapInfo.MapId);
        Assert.AreEqual(_replay.MapInfo.MapSize, result.MapInfo.MapSize);
        Assert.HasCount(10, result.Players);
        Assert.IsEmpty(result.Observers);
        Assert.HasCount(_replay.Messages.Count, result.Messages);
    }

    [TestMethod]
    public void TeamPropertiesTest()
    {
        DecodeReplay result = _replay.ToDecodeReplay();

        foreach (StormTeam team in new[] { StormTeam.Blue, StormTeam.Red })
        {
            Assert.AreEqual(_replay.GetTeamFinalLevel(team), result.TeamFinalLevel[team]);
            Assert.AreSequenceEqual(_replay.GetTeamBans(team), result.TeamBans[team]);
            Assert.HasCount(_replay.GetTeamLevels(team)!.Count, result.TeamLevels[team]!);
            Assert.HasCount(_replay.GetTeamXPBreakdown(team)!.Count, result.TeamXPBreakdown[team]!);
        }
    }

    [TestMethod]
    public void LicenseIdCatalogIsSortedTest()
    {
        DecodeReplay result = _replay.ToDecodeReplay();

        Assert.IsNotNull(result.LicenseIdCatalog);
        Assert.IsNotEmpty(result.LicenseIdCatalog);
        Assert.AreSequenceEqual(result.LicenseIdCatalog.Order(), result.LicenseIdCatalog);
    }

    [TestMethod]
    [DataRow(true, true)]
    [DataRow(true, false)]
    [DataRow(false, true)]
    [DataRow(false, false)]
    public void IncludeEventsTest(bool includeTrackerEvents, bool includeGameEvents)
    {
        // make sure there are events to exclude
        Assert.IsNotEmpty(_replay.TrackerEvents);
        Assert.IsNotEmpty(_replay.GameEvents);

        DecodeReplay result = _replay.ToDecodeReplay(includeTrackerEvents, includeGameEvents);

        Assert.HasCount(includeTrackerEvents ? _replay.TrackerEvents.Count : 0, result.TrackerEvents);
        Assert.HasCount(includeGameEvents ? _replay.GameEvents.Count : 0, result.GameEvents);
    }

    [TestMethod]
    public void EventsAreIncludedByDefaultTest()
    {
        DecodeReplay result = _replay.ToDecodeReplay();

        Assert.HasCount(_replay.TrackerEvents.Count, result.TrackerEvents);
        Assert.HasCount(_replay.GameEvents.Count, result.GameEvents);
    }
}