namespace HeroesDecode.Extensions;

internal static class StormReplayPregameExtensions
{
    extension(StormReplayPregame stormReplayPregame)
    {
        public DecodeReplayPregame ToDecodeReplayPregame()
        {
            return new()
            {
                BanMode = stormReplayPregame.BanMode,
                DisabledHeroes = [.. stormReplayPregame.DisabledHeroes],
                FirstDraftTeam = stormReplayPregame.FirstDraftTeam,
                GameMode = stormReplayPregame.GameMode,
                GamePrivacy = stormReplayPregame.GamePrivacy,
                GameSpeed = stormReplayPregame.GameSpeed,
                IsBattleLobbyParsed = stormReplayPregame.IsBattleLobbyPlayerInfoParsed,
                LobbyMode = stormReplayPregame.LobbyMode,
                MapInfo =
            {
                MapId = stormReplayPregame.MapId,
                MapLink = stormReplayPregame.MapLink,
                MapTitle = stormReplayPregame.MapTitle,
                DocumentId = stormReplayPregame.MapDocumentId,
                DocumentRegion = stormReplayPregame.MapDocumentRegion,
            },
                ObserversCount = stormReplayPregame.PlayersObserversCount,
                PlayersAndAICount = stormReplayPregame.PlayersCount,
                PlayersAndObserversCount = stormReplayPregame.PlayersWithObserversCount,
                RandomValue = stormReplayPregame.RandomValue,
                ReadyMode = stormReplayPregame.ReadyMode,
                Region = stormReplayPregame.Region,
                ReplayBuild = stormReplayPregame.ReplayBuild,
                ReplayOwner = stormReplayPregame.Owner?.ToonHandle?.ToString(),
                TeamSize = stormReplayPregame.TeamSize,
                TeamBans =
            {
                {
                    StormTeam.Blue, stormReplayPregame.GetTeamBans(StormTeam.Blue).ToList()
                },
                {
                    StormTeam.Red, stormReplayPregame.GetTeamBans(StormTeam.Red).ToList()
                },
            },
                Players = [.. stormReplayPregame.StormPlayers.Select(x => x.ToDecodePlayerPregame())],
                Observers = [.. stormReplayPregame.StormObservers.Select(x => x.ToDecodePlayerPregame())],
                LicenseIdCatalog = stormReplayPregame.LicenseIdCatalog?.Order().ToList(),
            };
        }
    }
}
