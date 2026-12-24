// options
Option<string> replayPathOption = new("--replay-path", "-p")
{
    Description = "File path of a Heroes of the Storm .StormReplay file or a directory",
    Required = true,
};

Option<bool> resultOnlyOption = new("--result-only")
{
    Description = "Will only show result of parsing, no map info or player info; --show-player-talents and --show-player-stats options will be overridden to false",
    DefaultValueFactory = _ => false,
};

Option<bool> showPlayerTalentsOption = new("--show-player-talents", "-t")
{
    Description = "Show the player's talent information",
    DefaultValueFactory = _ => false,
};

Option<bool> showPlayerStatsOption = new("--show-player-stats", "-s")
{
    Description = "Show the player's stats",
    DefaultValueFactory = _ => false,
};

Option<string> battlelobbyPathOption = new("--battlelobby-path", "-p")
{
    Description = "File path of a Heroes of the Storm .battlelobby file or a directory",
    Required = true,
};

Option<bool> parseMessageEventsOption = new("--parse-message-events")
{
    Description = "Allow the parsing of the message events",
    DefaultValueFactory = _ => true,
    Required = false,
};

Option<bool> parseTrackerEventsOption = new("--parse-tracker-events")
{
    Description = "Allow the parsing of tracker events",
    DefaultValueFactory = _ => true,
    Required = false,
};

Option<bool> parseTrackerUnitEventsOption = new("--parse-tracker-unit-events")
{
    Description = "Allow the parsing of tracker unit events",
    DefaultValueFactory = _ => true,
    Required = false,
};

Option<bool> parseGameEventsOption = new("--parse-game-events")
{
    Description = "Allow the parsing of the game events",
    DefaultValueFactory = _ => true,
    Required = false,
};

Option<bool> keepGameEventsOption = new("--keep-game-events")
{
    Description = "Keep the game events after parsing; if false, they are still parsed for the data that comes from them, but are not kept; only applies with --has-game-events",
    DefaultValueFactory = _ => true,
    Required = false,
};

Option<bool> hasTrackerEventsOption = new("--has-tracker-events")
{
    Description = "Add the tracker events to the output json",
    DefaultValueFactory = _ => false,
    Required = false,
};

Option<bool> hasGameEventsOption = new("--has-game-events")
{
    Description = "Add the game events to the output json",
    DefaultValueFactory = _ => false,
    Required = false,
};

Option<bool> hasLicenseCatalogOption = new("--has-license-catalog")
{
    Description = "Add the license catalog to the output json",
    DefaultValueFactory = _ => false,
    Required = false,
};

Option<bool> hasPlayerLicenseIdsOption = new("--has-player-license-ids")
{
    Description = "Add the player license ids to the output json",
    DefaultValueFactory = _ => false,
    Required = false,
};

Option<bool> hasPlayerAbilityCommandsOption = new("--has-player-ability-commands")
{
    Description = "Add the player ability commands to the output json",
    DefaultValueFactory = _ => false,
    Required = false,
};

Option<bool> includeAllMessageEventsOption = new("--include-all-message-events")
{
    Description = "Include all the message type events (default is only chat type messages)",
    DefaultValueFactory = _ => false,
    Required = false,
};

Option<bool> noJsonDisplayOption = new("--no-json-display")
{
    Description = "Do not display the json to the terminal",
    DefaultValueFactory = _ => false,
    Required = false,
};

Option<string> jsonOuputDirectoryOption = new("--output-directory", "-o")
{
    Description = "Set the directory for the output json file",
    Required = false,
};

// commands
Command pregameCommand = new("pregame", "View Heroes of the Storm battlelobby file data.")
{
    battlelobbyPathOption,
};

Command getReplayAsJsonCommand = new("get-json", "Get the data from the replay as json")
{
    replayPathOption,
    parseMessageEventsOption,
    parseTrackerEventsOption,
    parseTrackerUnitEventsOption,
    parseGameEventsOption,
    keepGameEventsOption,
    hasTrackerEventsOption,
    hasGameEventsOption,
    hasLicenseCatalogOption,
    hasPlayerLicenseIdsOption,
    hasPlayerAbilityCommandsOption,
    includeAllMessageEventsOption,
    noJsonDisplayOption,
    jsonOuputDirectoryOption,
};

Command getReplayPregameAsJsonCommand = new("get-pregame-json", "Get the data from the replay battlelobby as json")
{
    battlelobbyPathOption,
    hasLicenseCatalogOption,
    hasPlayerLicenseIdsOption,
    noJsonDisplayOption,
    jsonOuputDirectoryOption,
};

pregameCommand.SetAction(async (parseResult, cancellationToken) =>
{
    string battlelobbyPath = parseResult.GetValue(battlelobbyPathOption)!;

    await ParseBattlelobbyPath(battlelobbyPath, async (filePath) =>
    {
        PregameParse(filePath);
        await Task.CompletedTask;
    });
});

getReplayAsJsonCommand.SetAction(async (parseResult, cancellationToken) =>
{
    string replayPath = parseResult.GetValue(replayPathOption)!;
    bool parseMessageEvents = parseResult.GetValue(parseMessageEventsOption);
    bool parseTrackerEvents = parseResult.GetValue(parseTrackerEventsOption);
    bool parseTrackerUnitEvents = parseResult.GetValue(parseTrackerUnitEventsOption);
    bool parseGameEvents = parseResult.GetValue(parseGameEventsOption);
    bool keepGameEvents = parseResult.GetValue(keepGameEventsOption);
    bool hasTrackerEvents = parseResult.GetValue(hasTrackerEventsOption);
    bool hasGameEvents = parseResult.GetValue(hasGameEventsOption);
    bool hasLicenseCatalog = parseResult.GetValue(hasLicenseCatalogOption);
    bool hasPlayerLicenseIds = parseResult.GetValue(hasPlayerLicenseIdsOption);
    bool hasPlayerAbilityCommands = parseResult.GetValue(hasPlayerAbilityCommandsOption);
    bool includeAllMessageEvents = parseResult.GetValue(includeAllMessageEventsOption);
    bool noJsonDisplay = parseResult.GetValue(noJsonDisplayOption);
    string? jsonOuputDirectory = parseResult.GetValue(jsonOuputDirectoryOption);

    await ParseFilePath(replayPath, async (filePath) =>
    {
        await JsonParse(
            filePath,
            new ParseOptions()
            {
                AllowPTR = true,
                ShouldParseGameEvents = parseGameEvents,
                ShouldKeepGameEvents = keepGameEvents && hasGameEvents,
                ShouldParseTrackerEvents = parseTrackerEvents,
                ShouldParseTrackerUnitEvents = parseTrackerUnitEvents,
                ShouldParseMessageEvents = parseMessageEvents,
                ShouldParseLicenseCatalog = hasLicenseCatalog || hasPlayerLicenseIds,
            },
            new JsonAdditonalOptions()
            {
                HasTrackerEvents = hasTrackerEvents,
                HasGameEvents = hasGameEvents,
                HasLicenseCatalog = hasLicenseCatalog,
                HasPlayerLicenseIds = hasPlayerLicenseIds,
                HasPlayerAbilityCommands = hasPlayerAbilityCommands,
                IncludeAllMessageEvents = includeAllMessageEvents,
                NoJsonDislay = noJsonDisplay,
                OutputDirectory = jsonOuputDirectory,
            });
    });
});

getReplayPregameAsJsonCommand.SetAction(async (parseResult, cancellationToken) =>
{
    string battlelobbyPath = parseResult.GetValue(battlelobbyPathOption)!;
    bool hasLicenseCatalog = parseResult.GetValue(hasLicenseCatalogOption);
    bool hasPlayerLicenseIds = parseResult.GetValue(hasPlayerLicenseIdsOption);
    bool noJsonDisplay = parseResult.GetValue(noJsonDisplayOption);
    string? jsonOuputDirectory = parseResult.GetValue(jsonOuputDirectoryOption);

    await ParseBattlelobbyPath(battlelobbyPath, async (filePath) =>
    {
        await JsonPregameParse(
            filePath,
            new ParsePregameOptions()
            {
                AllowPTR = true,
                ShouldParseLicenseCatalog = hasLicenseCatalog || hasPlayerLicenseIds,
            },
            new JsonAdditonalOptions()
            {
                HasLicenseCatalog = hasLicenseCatalog,
                HasPlayerLicenseIds = hasPlayerLicenseIds,
                NoJsonDislay = noJsonDisplay,
                OutputDirectory = jsonOuputDirectory,
            });
    });
});

// rootcommand
RootCommand rootCommand = new("View Heroes of the Storm replay file data")
{
    replayPathOption,
    resultOnlyOption,
    showPlayerTalentsOption,
    showPlayerStatsOption,
    pregameCommand,
    getReplayAsJsonCommand,
    getReplayPregameAsJsonCommand,
};

rootCommand.SetAction(async (parseResult, cancellationToken) =>
{
    string replayPath = parseResult.GetValue(replayPathOption)!;
    bool resultOnly = parseResult.GetValue(resultOnlyOption);
    bool showPlayerTalents = parseResult.GetValue(showPlayerTalentsOption);
    bool showPlayerStats = parseResult.GetValue(showPlayerStatsOption);

    _resultOnly = resultOnly;
    if (!resultOnly)
    {
        _showPlayerTalents = showPlayerTalents;
        _showPlayerStats = showPlayerStats;
    }

    await ParseFilePath(replayPath, async (lastFile) =>
    {
        Parse(lastFile, resultOnly);
        await Task.CompletedTask;
    });
});

ParseResult parseResult = rootCommand.Parse(args);

int exitCode = await parseResult.InvokeAsync();

return exitCode == 0 ? _exitCode : exitCode;

static async Task ParseFilePath(string replayPath, Func<string, Task> parse)
{
    string? fileName = Path.GetFileName(replayPath);
    string? topDirectory = Path.GetDirectoryName(replayPath);
    if (fileName == "[last]" && Directory.Exists(topDirectory))
    {
        string? lastFile = new DirectoryInfo(topDirectory).GetFiles("*.StormReplay").OrderByDescending(x => x.LastWriteTimeUtc).FirstOrDefault()?.FullName;
        if (string.IsNullOrWhiteSpace(lastFile))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("No file found.");
            Console.ResetColor();
            _exitCode = 1;
        }
        else
        {
            await parse(lastFile);
        }
    }
    else if (File.Exists(replayPath))
    {
        await parse(replayPath);
    }
    else if (Directory.Exists(replayPath))
    {
        bool hasReplay = false;

        foreach (string? replayFile in Directory.EnumerateFiles(replayPath, "*.StormReplay", SearchOption.AllDirectories))
        {
            if (!string.IsNullOrEmpty(replayFile) && File.Exists(replayFile))
            {
                hasReplay = true;
                await parse(replayFile);
            }
        }

        if (!hasReplay)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("No file found.");
            Console.ResetColor();
            _exitCode = 1;
        }
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("No file or directory found.");
        Console.ResetColor();
        _exitCode = 1;
    }
}

static async Task ParseBattlelobbyPath(string battlelobbyPath, Func<string, Task> parse)
{
    if (File.Exists(battlelobbyPath))
    {
        await parse(battlelobbyPath);
    }
    else if (Directory.Exists(battlelobbyPath))
    {
        string filePath = Path.Join(battlelobbyPath, "replay.server.battlelobby");
        if (File.Exists(filePath))
        {
            await parse(filePath);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("No file found.");
            Console.ResetColor();
            _exitCode = 1;
        }
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("No file or directory found.");
        Console.ResetColor();
        _exitCode = 1;
    }
}

static void Parse(string replayPath, bool onlyResult)
{
    // may be parsing multiple replays, so clear the result of the previous one
    _failed = false;

    StormReplayResult stormReplayResult = StormReplay.Parse(replayPath, new ParseOptions()
    {
        AllowPTR = true,
        ShouldParseTrackerEvents = true,
        ShouldParseGameEvents = true,
        ShouldKeepGameEvents = false,
        ShouldParseMessageEvents = true,
    });

    if (stormReplayResult.Status == StormReplayParseStatus.Exception)
        _exitCode = 1;

    ResultLine(stormReplayResult, replayPath);

    if (!onlyResult)
    {
        GetInfo(stormReplayResult, replayPath);
    }
}

static async Task JsonParse(string replayPath, ParseOptions parseOptions, JsonAdditonalOptions jsonAdditonalOptions)
{
    StormReplayResult stormReplayResult = StormReplay.Parse(replayPath, parseOptions);

    if (stormReplayResult.Status == StormReplayParseStatus.Exception)
        _exitCode = 1;

    JsonResultLine(stormReplayResult);

    DecodeReplay jsonReplay = stormReplayResult.Replay.ToDecodeReplay(jsonAdditonalOptions.HasTrackerEvents, jsonAdditonalOptions.HasGameEvents);

    if (!jsonAdditonalOptions.HasLicenseCatalog)
        jsonReplay.LicenseIdCatalog = null;

    if (!jsonAdditonalOptions.HasPlayerLicenseIds)
    {
        foreach (DecodePlayer player in jsonReplay.Players.Concat(jsonReplay.Observers))
            player.LicenseIds = [];
    }

    if (!jsonAdditonalOptions.HasPlayerAbilityCommands)
    {
        foreach (DecodePlayer player in jsonReplay.Players.Concat(jsonReplay.Observers))
            player.AbilityCommands = [];
    }

    if (!jsonAdditonalOptions.IncludeAllMessageEvents)
        jsonReplay.Messages = [.. jsonReplay.Messages.Where(x => x.MessageEventType == StormMessageEventType.SChatMessage)];

    JsonSerializerOptions serializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
        },
    };

    if (!jsonAdditonalOptions.NoJsonDislay)
        Console.WriteLine(JsonSerializer.Serialize(jsonReplay, serializerOptions));

    if (!string.IsNullOrWhiteSpace(jsonAdditonalOptions.OutputDirectory))
    {
        Directory.CreateDirectory(jsonAdditonalOptions.OutputDirectory);

        using FileStream fileStream = File.Create(Path.Join(jsonAdditonalOptions.OutputDirectory, Path.ChangeExtension(Path.GetFileName(replayPath), ".json")));
        await JsonSerializer.SerializeAsync(fileStream, jsonReplay, serializerOptions);
        await fileStream.DisposeAsync();
    }
}

static async Task JsonPregameParse(string replayPath, ParsePregameOptions parsePregameOptions, JsonAdditonalOptions jsonAdditonalOptions)
{
    StormReplayPregameResult stormReplayPregameResult = StormReplayPregame.Parse(replayPath, parsePregameOptions);

    if (stormReplayPregameResult.Status == StormReplayPregameParseStatus.Exception)
        _exitCode = 1;

    JsonPregameResultLine(stormReplayPregameResult);

    DecodeReplayPregame jsonReplayPregame = stormReplayPregameResult.ReplayBattleLobby.ToDecodeReplayPregame();

    if (!jsonAdditonalOptions.HasLicenseCatalog)
        jsonReplayPregame.LicenseIdCatalog = null;

    if (!jsonAdditonalOptions.HasPlayerLicenseIds)
    {
        foreach (DecodePlayerPregame player in jsonReplayPregame.Players.Concat(jsonReplayPregame.Observers))
            player.LicenseIds = [];
    }

    JsonSerializerOptions serializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
        },
    };

    if (!jsonAdditonalOptions.NoJsonDislay)
        Console.WriteLine(JsonSerializer.Serialize(jsonReplayPregame, serializerOptions));

    if (!string.IsNullOrWhiteSpace(jsonAdditonalOptions.OutputDirectory))
    {
        Directory.CreateDirectory(jsonAdditonalOptions.OutputDirectory);

        using FileStream fileStream = File.Create(Path.Join(jsonAdditonalOptions.OutputDirectory, Path.ChangeExtension(Path.GetFileName(replayPath), ".json")));
        await JsonSerializer.SerializeAsync(fileStream, jsonReplayPregame, serializerOptions);
        await fileStream.DisposeAsync();
    }
}

static void ResultLine(StormReplayResult stormReplayResult, string replayPath)
{
    if (stormReplayResult.Status == StormReplayParseStatus.Success)
        Console.ForegroundColor = ConsoleColor.Green;
    else
        Console.ForegroundColor = ConsoleColor.Red;

    if (!_resultOnly)
    {
        Console.WriteLine(stormReplayResult.Status);
        Console.ResetColor();

        if (stormReplayResult.Status != StormReplayParseStatus.Success && stormReplayResult.Exception is not null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(stormReplayResult.Exception.StackTrace);
            Console.ResetColor();
            _failed = true;
        }
    }
    else
    {
        Console.Write(stormReplayResult.Status);
        Console.ResetColor();
        Console.WriteLine($" [{Path.GetFileName(replayPath)}] [{stormReplayResult.Replay.ReplayVersion}]");
    }
}

static void GetInfo(StormReplayResult stormReplayResult, string replayPath)
{
    StormReplay replay = stormReplayResult.Replay;

    List<StormPlayer> players = [.. replay.StormPlayers];

    Console.WriteLine($"{"File Name: ",InfoFieldWidth}{Path.GetFileName(replayPath)}");
    Console.WriteLine($"{"Game Mode: ",InfoFieldWidth}{replay.GameMode}");
    Console.WriteLine($"{"Map: ",InfoFieldWidth}{replay.MapInfo.MapName} [{replay.MapInfo.MapId}]");
    Console.WriteLine($"{"Version: ",InfoFieldWidth}{replay.ReplayVersion}");
    Console.WriteLine($"{"Region: ",InfoFieldWidth}{replay.Region}");
    Console.WriteLine($"{"Game Time: ",InfoFieldWidth}{replay.ReplayLength}");
    Console.WriteLine($"{"Lobby: ",InfoFieldWidth}{replay.LobbyMode}");
    Console.WriteLine($"{"Ready Mode: ",InfoFieldWidth}{replay.ReadyMode}");
    Console.WriteLine($"{"First Drft: ",InfoFieldWidth}{replay.FirstDraftTeam}");
    Console.WriteLine($"{"Ban Mode: ",InfoFieldWidth}{replay.BanMode}");
    Console.WriteLine($"{"Privacy: ",InfoFieldWidth}{replay.GamePrivacy}");

    if (replay.BanMode != StormBanMode.NotUsingBans)
    {
        TeamBansDisplay(replay.GetTeamBans(StormTeam.Blue), StormTeam.Blue);
        TeamBansDisplay(replay.GetTeamBans(StormTeam.Red), StormTeam.Red);
    }

    if (_failed)
        return;

    IEnumerable<StormPlayer> blueTeam = players.Where(x => x.Team == StormTeam.Blue);
    IEnumerable<StormPlayer> redTeam = players.Where(x => x.Team == StormTeam.Red);

    List<StormPlayer> observerPlayers = [.. replay.StormObservers];

    StormTeamDisplay(replay, blueTeam, StormTeam.Blue);
    StormTeamDisplay(replay, redTeam, StormTeam.Red);
    StormTeamDisplay(replay, observerPlayers, StormTeam.Observer);

    Console.WriteLine();
}

static void StormTeamDisplay(StormReplay replay, IEnumerable<StormPlayer> players, StormTeam team)
{
    Dictionary<long, PartyIconColor> partyPlayers = [];
    bool partyPurpleUsed = false;
    bool partyRedUsed = false;

    string teamName = string.Empty;

    if (team == StormTeam.Blue)
        teamName = "Team Blue";
    else if (team == StormTeam.Red)
        teamName = "Team Red";
    else if (team == StormTeam.Observer)
        teamName = "Observers";

    if ((replay.WinningTeam == StormTeam.Blue && team == StormTeam.Blue) ||
        (replay.WinningTeam == StormTeam.Red && team == StormTeam.Red))
        teamName += " (Winner)";

    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
    Console.WriteLine(teamName);
    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
    if (players.Any())
    {
        foreach (StormPlayer player in players)
        {
            PartyIconColor? partyIcon = null;

            if (player.PartyValue.HasValue)
            {
                if (partyPlayers.TryGetValue(player.PartyValue.Value, out PartyIconColor partyIconColor))
                {
                    partyIcon = partyIconColor;
                }
                else
                {
                    if (player.Team == StormTeam.Blue)
                    {
                        if (partyPurpleUsed)
                            partyIcon = PartyIconColor.Blue;
                        else
                            partyIcon = PartyIconColor.Purple;

                        partyPurpleUsed = true;
                    }
                    else if (player.Team == StormTeam.Red)
                    {
                        if (partyRedUsed)
                            partyIcon = PartyIconColor.Orange;
                        else
                            partyIcon = PartyIconColor.Red;

                        partyRedUsed = true;
                    }

                    // observers can be in a party, but do not have a party icon
                    if (partyIcon.HasValue)
                        partyPlayers.Add(player.PartyValue.Value, partyIcon.Value);
                }
            }

            PlayerInfo(player, partyIcon);
            Console.WriteLine();
        }
    }
    else
    {
        Console.WriteLine("(NONE)");
    }
}

static void PlayerInfo(StormPlayer player, PartyIconColor? partyIcon)
{
    ArgumentNullException.ThrowIfNull(player);

    if (player.PlayerType != PlayerType.Computer)
    {
        // party
        if (partyIcon.HasValue)
            Console.Write($"[{(int)partyIcon}]");
        else
            Console.Write($"{"[-]"}");

        // battletag
        if (!string.IsNullOrEmpty(player.BattleTagName))
            Console.WriteLine($"\u001b[1m{"Player: ",PlayerFieldWidth - 3}{player.BattleTagName}\u001b[0m");
        else
            Console.WriteLine($"\u001b[1m{"Player: ",PlayerFieldWidth - 3}{player.Name}\u001b[0m");

        // account level
        if (player.AccountLevel.HasValue && player.AccountLevel.Value > 0)
            Console.WriteLine($"{"Player Level: ",PlayerFieldWidth}{player.AccountLevel.Value}");
        else
            Console.WriteLine($"{"Player Level: ",PlayerFieldWidth}[Level:???]");

        // toon handle
        Console.WriteLine($"{"Player Toon: ",PlayerFieldWidth}{player.ToonHandle}");
    }
    else if (player.PlayerType == PlayerType.Computer)
    {
        Console.WriteLine($"[-] {player.Name}");
    }

    if (player.PlayerHero is not null)
    {
        if (player.HeroMasteryTiers.ToDictionary(x => x.HeroAttributeId, x => x.TierLevel).TryGetValue(player.PlayerHero.HeroAttributeId, out int tierLevel))
        {
            if (tierLevel == 2 && player.PlayerHero.HeroLevel < 25)
                player.PlayerHero.HeroLevel = 25;
            else if (tierLevel == 3 && player.PlayerHero.HeroLevel < 50)
                player.PlayerHero.HeroLevel = 50;
            else if (tierLevel == 4 && player.PlayerHero.HeroLevel < 75)
                player.PlayerHero.HeroLevel = 75;
            else if (tierLevel == 5 && player.PlayerHero.HeroLevel < 100)
                player.PlayerHero.HeroLevel = 100;
        }
    }

    if (player.PlayerType != PlayerType.Observer)
    {
        // hero name
        Console.WriteLine($"{"Hero Name: ",PlayerFieldWidth}{player.PlayerHero!.HeroName} [{player.PlayerHero.HeroUnitId}]");

        // hero level
        if (player.IsAutoSelect)
            Console.WriteLine($"{"Hero Level: ",PlayerFieldWidth}Auto");
        else
            Console.WriteLine($"{"Hero Level: ",PlayerFieldWidth}{player.PlayerHero.HeroLevel}");

        if (player.MatchAwards != null)
        {
            foreach (MatchAwardType matchAwardType in player.MatchAwards)
            {
                Console.WriteLine($"{"Award: ",PlayerFieldWidth}{matchAwardType}");
            }
        }

        // talents
        if (_showPlayerTalents)
        {
            Console.WriteLine();
            Console.WriteLine(" \u001b[4mTalents\u001b[0m");

            Console.Write($"{"Level 1:",10}");
            if (player.Talents.Count >= 1)
                Console.WriteLine($" {player.Talents[0].TalentNameId}");
            else
                Console.WriteLine();

            Console.Write($"{"Level 4:",10}");
            if (player.Talents.Count >= 2)
                Console.WriteLine($" {player.Talents[1].TalentNameId}");
            else
                Console.WriteLine();

            Console.Write($"{"Level 7:",10}");
            if (player.Talents.Count >= 3)
                Console.WriteLine($" {player.Talents[2].TalentNameId}");
            else
                Console.WriteLine();

            Console.Write($"{"Level 10:",10}");
            if (player.Talents.Count >= 4)
                Console.WriteLine($" {player.Talents[3].TalentNameId}");
            else
                Console.WriteLine();

            Console.Write($"{"Level 13:",10}");
            if (player.Talents.Count >= 5)
                Console.WriteLine($" {player.Talents[4].TalentNameId}");
            else
                Console.WriteLine();

            Console.Write($"{"Level 16:",10}");
            if (player.Talents.Count >= 6)
                Console.WriteLine($" {player.Talents[5].TalentNameId}");
            else
                Console.WriteLine();

            Console.Write($"{"Level 20:",10}");
            if (player.Talents.Count >= 7)
                Console.WriteLine($" {player.Talents[6].TalentNameId}");
            else
                Console.WriteLine();

            Console.WriteLine();
        }

        // stats
        if (_showPlayerStats)
        {
            Console.WriteLine();
            Console.WriteLine("\u001b[4mStatistics\u001b[0m");

            if (player.ScoreResult != null)
            {
                Console.WriteLine("\u001b[4mCombat\u001b[0m");
                Console.WriteLine($"{"Hero Kills:",StatisticsFieldWidth} {player.ScoreResult.SoloKills}");
                Console.WriteLine($"{"Assists:",StatisticsFieldWidth} {player.ScoreResult.Assists}");
                Console.WriteLine($"{"Takedowns:",StatisticsFieldWidth} {player.ScoreResult.Takedowns}");
                Console.WriteLine($"{"Deaths:",StatisticsFieldWidth} {player.ScoreResult.Deaths}");

                Console.WriteLine("\u001b[4mSiege\u001b[0m");
                Console.WriteLine($"{"Minion Damage:",StatisticsFieldWidth} {player.ScoreResult.MinionDamage}");
                Console.WriteLine($"{"Summon Damage:",StatisticsFieldWidth} {player.ScoreResult.SummonDamage}");
                Console.WriteLine($"{"Structure Damage:",StatisticsFieldWidth} {player.ScoreResult.StructureDamage}");
                Console.WriteLine($"{"Total Siege Damage:",StatisticsFieldWidth} {player.ScoreResult.SiegeDamage}");

                Console.WriteLine("\u001b[4mHero\u001b[0m");
                Console.WriteLine($"{"Hero Damage:",StatisticsFieldWidth} {player.ScoreResult.HeroDamage}");

                if (player.ScoreResult.DamageTaken > 0)
                    Console.WriteLine($"{"Damage Taken:",StatisticsFieldWidth} {player.ScoreResult.DamageTaken}");
                else
                    Console.WriteLine($"{"Damage Taken:",StatisticsFieldWidth}");

                if (player.ScoreResult.Healing > 0)
                    Console.WriteLine($"{"Healing/Shielding:",StatisticsFieldWidth} {player.ScoreResult.Healing}");
                else
                    Console.WriteLine($"{"Healing/Shielding:",StatisticsFieldWidth}");

                if (player.ScoreResult.SelfHealing > 0)
                    Console.WriteLine($"{"Self Healing:",StatisticsFieldWidth} {player.ScoreResult.SelfHealing}");
                else
                    Console.WriteLine($"{"Self Healing:",StatisticsFieldWidth}");

                Console.WriteLine($"{"Experience:",StatisticsFieldWidth} {player.ScoreResult.ExperienceContribution}");

                Console.WriteLine("\u001b[4mTime\u001b[0m");
                Console.WriteLine($"{"Spent Dead:",StatisticsFieldWidth} {player.ScoreResult.TimeSpentDead}");
                Console.WriteLine($"{"Rooting Heroes:",StatisticsFieldWidth} {player.ScoreResult.TimeRootingEnemyHeroes}");
                Console.WriteLine($"{"Silence Heroes:",StatisticsFieldWidth} {player.ScoreResult.TimeSilencingEnemyHeroes}");
                Console.WriteLine($"{"Stun Heroes:",StatisticsFieldWidth} {player.ScoreResult.TimeStunningEnemyHeroes}");
                Console.WriteLine($"{"CC Heroes:",StatisticsFieldWidth} {player.ScoreResult.TimeCCdEnemyHeroes}");
                Console.WriteLine($"{"On Fire:",StatisticsFieldWidth} {player.ScoreResult.OnFireTimeonFire}");

                Console.WriteLine("\u001b[4mOther\u001b[0m");
                if (player.ScoreResult.SpellDamage.HasValue && player.ScoreResult.SpellDamage.Value > 0)
                    Console.WriteLine($"{"Spell Damage:",StatisticsFieldWidth} {player.ScoreResult.SpellDamage}");
                else
                    Console.WriteLine($"{"Spell Damage:",StatisticsFieldWidth}");

                if (player.ScoreResult.PhysicalDamage.HasValue && player.ScoreResult.PhysicalDamage.Value > 0)
                    Console.WriteLine($"{"Physical Damage:",StatisticsFieldWidth} {player.ScoreResult.PhysicalDamage}");
                else
                    Console.WriteLine($"{"Physical Damage:",StatisticsFieldWidth}");

                Console.WriteLine($"{"Merc Damage:",StatisticsFieldWidth} {player.ScoreResult.CreepDamage}");
                Console.WriteLine($"{"Merc Camp Captures:",StatisticsFieldWidth} {player.ScoreResult.MercCampCaptures}");
                Console.WriteLine($"{"Watch Tower Captures:",StatisticsFieldWidth} {player.ScoreResult.WatchTowerCaptures}");
                Console.WriteLine($"{"Town Kills:",StatisticsFieldWidth} {player.ScoreResult.TownKills}");
                Console.WriteLine($"{"Minion Kills:",StatisticsFieldWidth} {player.ScoreResult.MinionKills}");
                Console.WriteLine($"{"Regen Globes:",StatisticsFieldWidth} {player.ScoreResult.RegenGlobes}");
            }
            else
            {
                Console.WriteLine("(NOT AVAILABLE)");
            }

            Console.WriteLine();
        }
    }
}

static void PregameParse(string battlelobbyPath)
{
    StormReplayPregameResult stormReplayPregameResult = StormReplayPregame.Parse(battlelobbyPath);

    if (stormReplayPregameResult.Status == StormReplayPregameParseStatus.Exception)
        _exitCode = 1;

    PregameResultLine(stormReplayPregameResult);

    if (_failed)
        return;

    PregameGetInfo(stormReplayPregameResult);
    Console.WriteLine();
}

static void PregameResultLine(StormReplayPregameResult stormReplayPregameResult)
{
    if (stormReplayPregameResult.Status == StormReplayPregameParseStatus.Success)
        Console.ForegroundColor = ConsoleColor.Green;
    else
        Console.ForegroundColor = ConsoleColor.Red;

    Console.WriteLine(stormReplayPregameResult.Status);
    Console.ResetColor();

    if (stormReplayPregameResult.Status != StormReplayPregameParseStatus.Success && stormReplayPregameResult.Exception is not null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(stormReplayPregameResult.Exception.StackTrace);
        Console.ResetColor();
        _failed = true;
    }
}

static void PregameGetInfo(StormReplayPregameResult stormReplayPregameResult)
{
    StormReplayPregame replay = stormReplayPregameResult.ReplayBattleLobby;

    List<PregameStormPlayer> players = [.. replay.StormPlayers];

    Console.WriteLine($"{"Game Mode: ",InfoFieldWidth}{replay.GameMode}");
    Console.WriteLine($"{"Map: ",InfoFieldWidth}{replay.MapTitle} [{replay.MapId}]");
    Console.WriteLine($"{"Build: ",InfoFieldWidth}{replay.ReplayBuild}");
    Console.WriteLine($"{"Region: ",InfoFieldWidth}{replay.Region}");
    Console.WriteLine($"{"Lobby: ",InfoFieldWidth}{replay.LobbyMode}");
    Console.WriteLine($"{"Ready Mode: ",InfoFieldWidth}{replay.ReadyMode}");
    Console.WriteLine($"{"First Drft: ",InfoFieldWidth}{replay.FirstDraftTeam}");
    Console.WriteLine($"{"Ban Mode: ",InfoFieldWidth}{replay.BanMode}");
    Console.WriteLine($"{"Privacy: ",InfoFieldWidth}{replay.GamePrivacy}");

    if (replay.BanMode != StormBanMode.NotUsingBans)
    {
        TeamBansDisplay(replay.GetTeamBans(StormTeam.Blue), StormTeam.Blue);
        TeamBansDisplay(replay.GetTeamBans(StormTeam.Red), StormTeam.Red);
    }

    List<PregameStormPlayer> observerPlayers = [.. replay.StormObservers];

    if (StormGameMode.NormalGameModes.HasFlag(replay.GameMode) || replay.GameMode == StormGameMode.Cooperative)
    {
        // assume first 5 players are team blue
        IEnumerable<PregameStormPlayer> blueTeam = replay.StormPlayers.Take(5);
        IEnumerable<PregameStormPlayer> redTeam = replay.StormPlayers.Skip(5).Take(5);

        PregameStormTeamDisplay(replay, blueTeam, StormTeam.Blue);
        PregameStormTeamDisplay(replay, redTeam, StormTeam.Red);
    }
    else if (replay.GameMode == StormGameMode.Brawl)
    {
        IEnumerable<PregameStormPlayer> blueTeam = replay.StormPlayers.Take(5);
        PregameStormTeamDisplay(replay, blueTeam, StormTeam.Blue);

        if (replay.PlayersCount > 5)
        {
            IEnumerable<PregameStormPlayer> redTeam = replay.StormPlayers.Skip(5).Take(5);
            PregameStormTeamDisplay(replay, redTeam, StormTeam.Red);
        }
    }
    else
    {
        // for custom games, players are mixed, no way to tell which player on team
        PregameStormTeamDisplay(replay, replay.StormPlayers, StormTeam.Unknown);
    }

    PregameStormTeamDisplay(replay, observerPlayers, StormTeam.Observer);
}

static void PregameStormTeamDisplay(StormReplayPregame replay, IEnumerable<PregameStormPlayer> players, StormTeam team)
{
    Dictionary<long, PartyIconColor> partyPlayers = [];
    bool partyPurpleUsed = false;
    bool partyRedUsed = false;
    bool partyBlueUsed = false;
    bool partyOrangeUsed = false;

    string teamName = string.Empty;

    if (team == StormTeam.Blue)
        teamName = "Team Blue";
    else if (team == StormTeam.Red)
        teamName = "Team Red";
    else if (team == StormTeam.Observer)
        teamName = "Observers";
    else if (team == StormTeam.Unknown)
        teamName = "Unknown";

    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
    Console.WriteLine(teamName);
    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
    if (players.Any())
    {
        foreach (PregameStormPlayer player in players)
        {
            PartyIconColor? partyIcon = null;

            if (player.PartyValue.HasValue)
            {
                if (partyPlayers.TryGetValue(player.PartyValue.Value, out PartyIconColor partyIconColor))
                {
                    partyIcon = partyIconColor;
                }
                else
                {
                    if (team == StormTeam.Blue)
                    {
                        if (partyPurpleUsed)
                            partyIcon = PartyIconColor.Blue;
                        else
                            partyIcon = PartyIconColor.Purple;

                        partyPurpleUsed = true;
                    }
                    else if (team == StormTeam.Red)
                    {
                        if (partyRedUsed)
                            partyIcon = PartyIconColor.Orange;
                        else
                            partyIcon = PartyIconColor.Red;

                        partyRedUsed = true;
                    }
                    else if (team == StormTeam.Unknown)
                    {
                        if (!partyBlueUsed)
                        {
                            partyIcon = PartyIconColor.Blue;
                            partyBlueUsed = true;
                        }
                        else if (!partyPurpleUsed)
                        {
                            partyIcon = PartyIconColor.Purple;
                            partyPurpleUsed = true;
                        }
                        else if (!partyRedUsed)
                        {
                            partyIcon = PartyIconColor.Red;
                            partyRedUsed = true;
                        }
                        else if (!partyOrangeUsed)
                        {
                            partyIcon = PartyIconColor.Orange;
                            partyOrangeUsed = true;
                        }
                    }

                    // observers, or a custom game with more parties than icons, do not have a party icon
                    if (partyIcon.HasValue)
                        partyPlayers.Add(player.PartyValue.Value, partyIcon.Value);
                }
            }

            PregamePlayerInfo(player, partyIcon);
            Console.WriteLine();
        }
    }
    else
    {
        Console.WriteLine("(NONE)");
    }
}

static void PregamePlayerInfo(PregameStormPlayer player, PartyIconColor? partyIcon)
{
    ArgumentNullException.ThrowIfNull(player);

    if (player.PlayerType != PlayerType.Computer)
    {
        // party
        if (partyIcon.HasValue)
            Console.Write($"[{(int)partyIcon}]");
        else
            Console.Write($"{"[-]"}");

        // battletag
        if (!string.IsNullOrEmpty(player.BattleTagName))
            Console.WriteLine($"\u001b[1m{"Player: ",PlayerFieldWidth - 3}{player.BattleTagName}\u001b[0m");
        else
            Console.WriteLine($"\u001b[1m{"Player: ",PlayerFieldWidth - 3}{player.Name}\u001b[0m");

        // account level
        if (player.AccountLevel.HasValue && player.AccountLevel.Value > 0)
            Console.WriteLine($"{"Player Level: ",PlayerFieldWidth}{player.AccountLevel.Value}");
        else
            Console.WriteLine($"{"Player Level: ",PlayerFieldWidth}[Level:???]");

        // toon handle
        Console.WriteLine($"{"Player Toon: ",PlayerFieldWidth}{player.ToonHandle}");
    }
    else if (player.PlayerType == PlayerType.Computer)
    {
        Console.WriteLine($"[-] {player.Name}");
    }

    int? hmt = player.PlayerHero!.HeroMasteryTier;

    if (hmt.HasValue)
    {
        if (hmt.Value == 2 && player.PlayerHero.HeroLevel < 25)
            player.PlayerHero.HeroLevel = 25;
        else if (hmt.Value == 3 && player.PlayerHero.HeroLevel < 50)
            player.PlayerHero.HeroLevel = 50;
        else if (hmt.Value == 4 && player.PlayerHero.HeroLevel < 75)
            player.PlayerHero.HeroLevel = 75;
        else if (hmt.Value == 5 && player.PlayerHero.HeroLevel < 100)
            player.PlayerHero.HeroLevel = 100;
    }

    if (player.PlayerType != PlayerType.Observer)
    {
        // hero level
        if (string.IsNullOrWhiteSpace(player.PlayerHero.HeroAttributeId))
        {
            Console.WriteLine($"{"Hero Level: ",PlayerFieldWidth}Auto");
            Console.WriteLine($"{"Hero AttId: ",PlayerFieldWidth}Auto");
        }
        else
        {
            Console.WriteLine($"{"Hero Level: ",PlayerFieldWidth}{player.PlayerHero.HeroLevel}");
            Console.WriteLine($"{"Hero AttId: ",PlayerFieldWidth}{player.PlayerHero!.HeroAttributeId}");
        }
    }
}

static void TeamBansDisplay(IReadOnlyList<string?> teamBans, StormTeam team)
{
    Console.WriteLine();
    Console.WriteLine($"Team {team} Bans:");

    for (int i = 0; i < teamBans.Count; i++)
    {
        DisplayBans(teamBans, i);
    }

    static void DisplayBans(IReadOnlyList<string?> teamBans, int i)
    {
        string? item = teamBans[i];

        string heroAttId = string.Empty;
        if (string.IsNullOrWhiteSpace(item))
            heroAttId = "<NONE>";
        else
            heroAttId = item;

        Console.WriteLine($"{$"Ban {i + 1}: ",InfoFieldWidth}{heroAttId}");
    }
}

static void JsonResultLine(StormReplayResult stormReplayResult)
{
    if (stormReplayResult.Status != StormReplayParseStatus.Success)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(stormReplayResult.Status);

        if (stormReplayResult.Exception is not null)
        {
            Console.WriteLine(stormReplayResult.Exception.StackTrace);
            Console.ResetColor();
            _failed = true;
        }
    }
}

static void JsonPregameResultLine(StormReplayPregameResult stormReplayPregameResult)
{
    if (stormReplayPregameResult.Status != StormReplayPregameParseStatus.Success)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(stormReplayPregameResult.Status);

        if (stormReplayPregameResult.Exception is not null)
        {
            Console.WriteLine(stormReplayPregameResult.Exception.StackTrace);
            Console.ResetColor();
            _failed = true;
        }
    }
}

public partial class Program
{
    private const int InfoFieldWidth = 12;
    private const int PlayerFieldWidth = 14;
    private const int StatisticsFieldWidth = 21;

    private static bool _resultOnly = false;
    private static bool _showPlayerTalents = false;
    private static bool _showPlayerStats = false;

    private static bool _failed = false;

    // set to 1 when any file is missing or could not be parsed
    private static int _exitCode = 0;
}