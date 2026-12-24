namespace HeroesDecode.Tests.Extensions;

[TestClass]
public class PlayerExtensionsTests
{
    private readonly ToonHandle _toonHandle = new()
    {
        Region = 1,
        ProgramId = 0x4865726F,
        Realm = 1,
        Id = 123,
        ShortcutId = "T:123",
    };

    [TestMethod]
    public void ToDecodePlayerTest()
    {
        StormPlayer player = new()
        {
            Name = "Player",
            BattleTagName = "Player#1234",
            ToonHandle = _toonHandle,
            PlayerType = PlayerType.Human,
            PlayerHero = new PlayerHero() { HeroName = "Abathur" },
            Team = StormTeam.Red,
            Handicap = 100,
            IsWinner = true,
            IsVoiceSilenced = true,
            IsAutoSelect = true,
            IsPlatformMac = true,
            AccountLevel = 500,
            PartyValue = 99,
            PortraitLicenseId = 1,
            PortraitUnlockableId = 2,
            PortraitBorderUnlockableId = 3,
            ComputerDifficulty = ComputerDifficulty.Elite,
        };

        DecodePlayer result = player.ToDecodePlayer();

        Assert.AreEqual("Player", result.Name);
        Assert.AreEqual("Player#1234", result.BattleTagName);
        Assert.AreEqual("1-Hero-1-123", result.PlayerToonId);
        Assert.AreEqual("T:123", result.PlayerShortcutId);
        Assert.AreEqual(PlayerType.Human, result.PlayerType);
        Assert.AreSame(player.PlayerHero, result.PlayerHero);
        Assert.AreEqual(StormTeam.Red, result.Team);
        Assert.AreEqual(100, result.Handicap);
        Assert.IsTrue(result.IsWinner);
        Assert.IsFalse(result.IsSilenced);
        Assert.IsTrue(result.IsVoiceSilenced);
        Assert.IsNull(result.IsBlizzardStaff);
        Assert.IsTrue(result.IsAutoSelect);
        Assert.IsTrue(result.IsPlatformMac);
        Assert.AreEqual(500, result.AccountLevel);
        Assert.AreEqual(99, result.PartyValue);
        Assert.AreEqual(1, result.PortraitLicenseId);
        Assert.AreEqual(2, result.PortraitUnlockableId);
        Assert.AreEqual(3, result.PortraitBorderUnlockableId);
        Assert.AreEqual(ComputerDifficulty.Elite, result.ComputerDifficulty);
    }

    [TestMethod]
    public void ToDecodePlayerWithNoDataTest()
    {
        DecodePlayer result = new StormPlayer().ToDecodePlayer();

        Assert.IsNull(result.PlayerToonId);
        Assert.IsNull(result.PlayerShortcutId);
        Assert.IsNull(result.PlayerHero);
        Assert.IsNull(result.ScoreResult);
        Assert.IsNull(result.MatchAwards);
        Assert.IsEmpty(result.HeroTalents);
        Assert.IsEmpty(result.Disconnects);
    }

    [TestMethod]
    public void ToDecodePlayerPregameTest()
    {
        PregameStormPlayer player = new()
        {
            BattleTagName = "Player#1234",
            ToonHandle = _toonHandle,
            PlayerType = PlayerType.Human,
            PlayerSlotType = PlayerSlotType.Human,
            PlayerHero = new PregamePlayerHero() { HeroAttributeId = "Abat" },
            Team = StormTeam.Blue,
            IsSilenced = true,
            HasActiveBoost = true,
            IsBanChooser = true,
            IsReplayOwner = true,
            AccountLevel = 500,
            PartyValue = 99,
            PortraitUnlockableId = 2,
            PortraitBorderUnlockableId = 3,
        };

        DecodePlayerPregame result = player.ToDecodePlayerPregame();

        Assert.AreEqual("Player", result.Name);
        Assert.AreEqual("Player#1234", result.BattleTagName);
        Assert.AreEqual("1-Hero-1-123", result.PlayerToonId);
        Assert.AreEqual("T:123", result.PlayerShortcutId);
        Assert.AreEqual(PlayerType.Human, result.PlayerType);
        Assert.AreEqual(PlayerSlotType.Human, result.PlayerSlotType);
        Assert.AreSame(player.PlayerHero, result.PlayerHero);
        Assert.AreEqual(StormTeam.Blue, result.Team);
        Assert.IsTrue(result.IsSilenced);
        Assert.IsTrue(result.HasActiveBoost);
        Assert.IsTrue(result.IsBanChooser);
        Assert.IsTrue(result.IsReplayOwner);
        Assert.AreEqual(500, result.AccountLevel);
        Assert.AreEqual(99, result.PartyValue);
        Assert.AreEqual(2, result.PortraitUnlockableId);
        Assert.AreEqual(3, result.PortraitBorderUnlockableId);
    }
}