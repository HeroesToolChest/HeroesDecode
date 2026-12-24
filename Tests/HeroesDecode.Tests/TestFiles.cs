namespace HeroesDecode.Tests;

internal static class TestFiles
{
    // cooperative game, one human with nine AI players, team blue wins
    public static string AIReplay { get; } = Path.Combine(AppContext.BaseDirectory, "Replays", "AIDragonShire1_75589.StormR");

    // sandbox game, one player and one observer, both with chat messages
    public static string ObserverReplay { get; } = Path.Combine(AppContext.BaseDirectory, "Replays", "ObserversTeamChat1.StormR");

    // custom game with bans, has observers that are in a party
    public static string ObserverPartyReplay { get; } = Path.Combine(AppContext.BaseDirectory, "Replays", "CustomHGC2018BattlefieldofEternity1_68509.StormR");

    // ARAM game, has a party on team blue
    public static string AramBattlelobby { get; } = Path.Combine(AppContext.BaseDirectory, "BattleLobbys", "replay.server.ARAM2_93640.battlelobby");

    // custom game with bans and three observers
    public static string CustomBattlelobby { get; } = Path.Combine(AppContext.BaseDirectory, "BattleLobbys", "replay.server.Custom2_98348.battlelobby");
}