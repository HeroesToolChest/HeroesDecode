namespace HeroesDecode.Tests.Extensions;

[TestClass]
public class EventExtensionsTests
{
    private const string ToonId = "1-Hero-1-123";

    private readonly StormPlayer _player = new()
    {
        Name = "Player",
        Team = StormTeam.Red,
        ToonHandle = new ToonHandle() { Region = 1, ProgramId = 0x4865726F, Realm = 1, Id = 123 },
    };

    [TestMethod]
    public void ToDecodeTeamChatMessageTest()
    {
        ChatMessage chatMessage = new()
        {
            MessageSender = _player,
            MessageTarget = StormMessageTarget.Allies,
            Text = "hello",
            Timestamp = TimeSpan.FromSeconds(30),
        };

        DecodeTeamChatMessage result = chatMessage.ToDecodeTeamChatMessage();

        Assert.AreEqual(ToonId, result.PlayerSender);
        Assert.AreEqual(StormMessageTarget.Allies, result.MessageTarget);
        Assert.AreEqual("hello", result.Text);
        Assert.AreEqual(TimeSpan.FromSeconds(30), result.Timestamp);
    }

    [TestMethod]
    public void ToDecodeMessageTest()
    {
        ChatMessage chatMessage = new()
        {
            MessageSender = _player,
            MessageEventType = StormMessageEventType.SChatMessage,
            Text = "hello",
            Timestamp = TimeSpan.FromSeconds(30),
        };

        DecodeMessage result = chatMessage.ToDecodeMessage();

        Assert.AreEqual(ToonId, result.PlayerSender);
        Assert.AreEqual(StormMessageEventType.SChatMessage, result.MessageEventType);
        Assert.AreEqual(chatMessage.Message, result.Message);
        Assert.AreEqual(TimeSpan.FromSeconds(30), result.Timestamp);
    }

    [TestMethod]
    public void ToDecodeDraftPickTest()
    {
        StormDraftPick draftPick = new()
        {
            Player = _player,
            HeroSelected = "Abathur",
            PickType = StormDraftPickType.Picked,
        };

        DecodeDraftPick result = draftPick.ToDecodeDraftPick();

        Assert.AreEqual(ToonId, result.Player);
        Assert.AreEqual("Abathur", result.SelectedHeroId);
        Assert.AreEqual(StormDraftPickType.Picked, result.PickType);
        Assert.AreEqual(StormTeam.Red, result.Team);
    }

    [TestMethod]
    public void ToDecodeGameEventsTest()
    {
        StormGameEventData data = new(5);
        StormGameEvent gameEvent = new(_player, TimeSpan.FromSeconds(30), StormGameEventType.SCmdEvent, data);

        DecodeGameEvents result = gameEvent.ToDecodeGameEvents();

        Assert.AreEqual(ToonId, result.Player);
        Assert.AreEqual(StormGameEventType.SCmdEvent, result.GameEventType);
        Assert.AreEqual(TimeSpan.FromSeconds(30), result.TimeStamp);
        Assert.AreEqual(data.ToJson(), result.Data);
    }

    [TestMethod]
    public void NoPlayerTest()
    {
        Assert.IsNull(new ChatMessage().ToDecodeTeamChatMessage().PlayerSender);
        Assert.IsNull(new ChatMessage().ToDecodeMessage().PlayerSender);
        Assert.IsNull(new StormDraftPick().ToDecodeDraftPick().Player);
        Assert.IsNull(new StormGameEvent(null, TimeSpan.Zero).ToDecodeGameEvents().Player);
    }

    [TestMethod]
    public void NoDataTest()
    {
        StormTrackerEvent trackerEvent = new(StormTrackerEventType.StatGameEvent, TimeSpan.FromSeconds(30));

        DecodeTrackerEvent result = trackerEvent.ToDecodeTrackerEvent();

        Assert.AreEqual(StormTrackerEventType.StatGameEvent, result.TrackerEventType);
        Assert.AreEqual(TimeSpan.FromSeconds(30), result.Timestamp);
        Assert.IsNull(result.Data);
        Assert.IsNull(new StormGameEvent(null, TimeSpan.Zero).ToDecodeGameEvents().Data);
    }
}