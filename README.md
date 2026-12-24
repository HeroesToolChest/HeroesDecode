# Heroes Decode
[![Build](https://github.com/HeroesToolChest/HeroesDecode/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/HeroesToolChest/HeroesDecode/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/release/HeroesToolChest/HeroesDecode.svg)](https://github.com/HeroesToolChest/HeroesDecode/releases/latest)
[![NuGet](https://img.shields.io/nuget/v/HeroesDecode.svg)](https://www.nuget.org/packages/HeroesDecode/)

Heroes Decode is a .NET command line tool that parses data from Heroes of the Storm replay files (.StormReplay) as well as parsing data from a match loading screen from the `.battlelobby` file.

Basic data is displayed in the terminal. To get the full data, use the `get-json` command.

The parsing is done by the library [Heroes Storm Replay Parser](https://github.com/HeroesToolChest/Heroes.StormReplayParser).

## Installation
### Dotnet Global Tool (Recommended)
Download and install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

Once installed, run the following command:
```
dotnet tool install --global HeroesDecode
```

To update to a newer version, run the following command:
```
dotnet tool update --global HeroesDecode
```

### Zip File Download - Framework-Dependent Deployment (fdd)
Portable to any operating system.

Download and install the [.NET 10 Runtime or SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

Download and extract the latest `HeroesDecode.*-fdd-any` archive file from the [releases](https://github.com/HeroesToolChest/HeroesDecode/releases) page.

### Zip File Download - Framework-Dependent Executable (fde)
Runs only on a selected operating system and architecture.

Download and install the [.NET 10 Runtime or SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

Download and extract the latest `HeroesDecode.*-fde-<OS>-<ARCH>` archive file from the [releases](https://github.com/HeroesToolChest/HeroesDecode/releases) page for a selected operating system and architecture.

### Zip File Download - Self-Contained Deployment (scd)
Runs only on a selected operating system and architecture. No runtime or SDK is required.

Download and extract the latest `HeroesDecode.*-scd-<OS>-<ARCH>` archive file from the [releases](https://github.com/HeroesToolChest/HeroesDecode/releases) page for a selected operating system and architecture.

This archive file contains everything that is needed to run the dotnet app without .NET being installed, so the archive file is larger.

## Usage
If installed as a Dotnet Global Tool, the app can be run with one of the following commands:
```
dotnet heroes-decode -h
dotnet-heroes-decode -h
```

If installed as a Framework-Dependent Deployment (fdd), run the following command from the extracted directory:
```
dotnet HeroesDecode.dll -h
```

If installed as a Framework-Dependent Executable (fde) or Self-Contained Deployment (scd), run one of the following commands from the extracted directory:
```
# Windows (cmd):
HeroesDecode -h

# Windows (powershell):
.\HeroesDecode -h

# macOS or Linux:
./HeroesDecode -h
```

The examples in this file use the Dotnet Global Tool command `dotnet-heroes-decode`. For the other installation methods, replace it with the matching command above.

Output of the -h option
```
Description:
  View Heroes of the Storm replay file data

Usage:
  dotnet-heroes-decode [command] [options]

Options:
  -p, --replay-path <replay-path> (REQUIRED)  File path of a Heroes of the Storm .StormReplay file or a directory
  --result-only                               Will only show result of parsing, no map info or player info; --show-player-talents and --show-player-stats options will be overridden to false
  -t, --show-player-talents                   Show the player's talent information
  -s, --show-player-stats                     Show the player's stats
  -?, -h, --help                              Show help and usage information
  --version                                   Show version information

Commands:
  pregame           View Heroes of the Storm battlelobby file data.
  get-json          Get the data from the replay as json
  get-pregame-json  Get the data from the replay battlelobby as json
```

Example command to parse a replay file.
```
dotnet-heroes-decode --replay-path "C:\ReplayFiles\BattleFieldOfEternity.StormReplay"
```

Example output from the previous command.
```
Success
 File Name: BattleFieldOfEternity.StormReplay
 Game Mode: Custom
       Map: Battlefield of Eternity [BattlefieldOfEternity]
   Version: 2.51.1.80702
    Region: US
 Game Time: 00:17:25
     Lobby: TournamentDraft
Ready Mode: FCFS
First Drft: CoinToss
  Ban Mode: MidBan
   Privacy: NoMatchHistory

Team Blue Bans:
     Ban 1: Genj
     Ban 2: Diab
     Ban 3: <NONE>

Team Red Bans:
     Ban 1: Maie
     Ban 2: Tra0
     Ban 3: <NONE>
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Team Blue (Winner)
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
[-]   Player: Apple#1111
Player Level: 1000
 Player Toon: 1-Hero-1-1122334
   Hero Name: Jaina [HeroJaina]
  Hero Level: Auto
       Award: MostVengeancesPerformed

[0]   Player: Banana#2222
Player Level: 500
 Player Toon: 1-Hero-1-2121212
   Hero Name: Li-Ming [HeroWizard]
  Hero Level: 12
       Award: MVP

[0]   Player: Grapes#3333
Player Level: 1566
 Player Toon: 1-Hero-1-4343434
   Hero Name: Zul'jin [HeroZuljin]
  Hero Level: 100
       Award: MostHeroDamageDone

[0]   Player: Mango#4444
Player Level: 1961
 Player Toon: 1-Hero-1-7878788
   Hero Name: Tychus [HeroTychus]
  Hero Level: Auto

[-]   Player: Orange#5555
Player Level: 633
 Player Toon: 1-Hero-1-5454545
   Hero Name: Stukov [HeroStukov]
  Hero Level: Auto
       Award: MostHealing

~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Team Red
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
[-]   Player: Grapefruit#6666
Player Level: 1885
 Player Toon: 1-Hero-1-22222
   Hero Name: Kharazim [HeroMonk]
  Hero Level: Auto

[5]   Player: Avacado#7777
Player Level: 960
 Player Toon: 1-Hero-1-777777
   Hero Name: Raynor [HeroRaynor]
  Hero Level: 5

[5]   Player: Strawberries#8888
Player Level: 637
 Player Toon: 1-Hero-1-111111
   Hero Name: Mephisto [HeroMephisto]
  Hero Level: 15

[-]   Player: Lemon#9999
Player Level: 1466
 Player Toon: 1-Hero-1-999999
   Hero Name: Qhira [HeroNexusHunter]
  Hero Level: Auto

[-]   Player: Olive#0000
Player Level: 2030
 Player Toon: 1-Hero-1-666666
   Hero Name: Johanna [HeroCrusader]
  Hero Level: Auto
       Award: MostTeamfightDamageTaken

~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Observers
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
(NONE)
```

## Options
### Replay Path (-p, --replay-path)

Can be either the path to a replay file or a directory. If it is a directory, every `.StormReplay` file in it and its subdirectories is parsed, and setting the option `--result-only` is recommended.

The file name can also be set to `[last]` to parse the most recently modified replay file in that directory. Subdirectories are not searched. The `get-json` command also accepts `[last]`.

Example of using `[last]`.
```
--replay-path "C:\ReplayFiles\[last]"
```

***

### Result Only (--result-only)

Only the result of the parsing as well as the file name and the replay version will be outputted. This will also override the options `--show-player-talents` and `--show-player-stats` to false.

Example.
```
Success [2019-06-20 19.23.36 Garden of Terror.StormReplay] [2.46.0.74739]
```

***

### Show Player Talents (-t, --show-player-talents)

Shows the player's talents.

Example.
```
Talents
  Level 1: AnaShrikeVampiricRounds
  Level 4: AnaOverdose
  Level 7: AnaSleepDartNightTerrors
 Level 10: AnaHeroicAbilityNanaBoost
 Level 13: AnaHealingDartSmellingSalts
 Level 16: AnaDetachableBoxMagazine
 Level 20: AnaDynamicOptics
```

***

### Show Player Stats (-s, --show-player-stats)

Shows the player's statistics.

Example.
```
Statistics
Combat
          Hero Kills: 9
             Assists: 31
           Takedowns: 40
              Deaths: 2
Siege
       Minion Damage: 49665
       Summon Damage: 0
    Structure Damage: 9843
  Total Siege Damage: 59508
Hero
         Hero Damage: 91884
        Damage Taken: 119834
   Healing/Shielding:
        Self Healing: 33557
          Experience: 27230
Time
          Spent Dead: 00:00:54
      Rooting Heroes: 00:00:00
      Silence Heroes: 00:00:00
         Stun Heroes: 00:01:54
           CC Heroes: 00:11:58
             On Fire: 00:00:40
Other
        Spell Damage:
     Physical Damage:
         Merc Damage: 0
  Merc Camp Captures: 0
Watch Tower Captures: 0
          Town Kills: 0
        Minion Kills: 0
        Regen Globes: 0
```

## Commands
### pregame
```
Description:
  View Heroes of the Storm battlelobby file data.

Usage:
  dotnet-heroes-decode pregame [options]

Options:
  -p, --battlelobby-path <battlelobby-path> (REQUIRED)  File path of a Heroes of the Storm .battlelobby file or a directory
  -?, -h, --help                                        Show help and usage information
```

Parses a `replay.server.battlelobby` file. The `.battlelobby` file is created at the start of the loading screen.

If `--battlelobby-path` is a directory, the `replay.server.battlelobby` file in that directory is parsed.

On Windows, the default location is `C:\Users\<USER>\AppData\Local\Temp\Heroes of the Storm\TempWriteReplayP1\replay.server.battlelobby`. The `Temp\Heroes of the Storm` directory is deleted after the game (not the match) has closed.

Example output:
```
Success
 Game Mode: ARAM
       Map: Industrial District [IndustrialDistrict]
     Build: 91418
    Region: US
     Lobby: Standard
Ready Mode: FCFS
First Drft: CoinToss
  Ban Mode: NotUsingBans
   Privacy: Normal
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Team Blue
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
[-]   Player: Apple#1111
Player Level: 1463
 Player Toon: 1-Hero-1-1122334
  Hero Level: 10
  Hero AttId: Murk

[0]   Player: Banana#2222
Player Level: 477
 Player Toon: 1-Hero-1-2121212
  Hero Level: 100
  Hero AttId: Tass

[0]   Player: Grapes#3333
Player Level: 393
 Player Toon: 1-Hero-1-4343434
  Hero Level: 200
  Hero AttId: Nova

[0]   Player: Mango#4444
Player Level: 896
 Player Toon: 1-Hero-1-7878788
  Hero Level: 3000
  Hero AttId: VALE

[-]   Player: Orange#5555
Player Level: 882
 Player Toon: 1-Hero-1-5454545
  Hero Level: 54
  Hero AttId: Vari

~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Team Red
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
[-]   Player: Grapefruit#6666
Player Level: 3000
 Player Toon: 1-Hero-1-22222
  Hero Level: 1
  Hero AttId: Tra0

[-]   Player: Avacado#7777
Player Level: 1000
 Player Toon: 1-Hero-1-777777
  Hero Level: 1
  Hero AttId: Genj

[-]   Player: Strawberries#8888
Player Level: 2000
 Player Toon: 1-Hero-1-111111
  Hero Level: 1
  Hero AttId: Abat

[5]   Player: Lemon#9999
Player Level: 800
 Player Toon: 1-Hero-1-999999
  Hero Level: 1
  Hero AttId: Mdvh

[5]   Player: Olive#0000
Player Level: 1900
 Player Toon: 1-Hero-1-666666
  Hero Level: 1
  Hero AttId: DECK

~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Observers
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
(NONE)
```
### get-json
```
Description:
  Get the data from the replay as json

Usage:
  dotnet-heroes-decode get-json [options]

Options:
  -p, --replay-path <replay-path> (REQUIRED)  File path of a Heroes of the Storm .StormReplay file or a directory
  --parse-message-events                      Allow the parsing of the message events [default: true]
  --parse-tracker-events                      Allow the parsing of tracker events [default: true]
  --parse-tracker-unit-events                 Allow the parsing of tracker unit events [default: true]
  --parse-game-events                         Allow the parsing of the game events [default: true]
  --keep-game-events                          Keep the game events after parsing; if false, they are still parsed for the data that comes from them, but are not kept; only applies with --has-game-events [default: true]
  --has-tracker-events                        Add the tracker events to the output json
  --has-game-events                           Add the game events to the output json
  --has-license-catalog                       Add the license catalog to the output json
  --has-player-license-ids                    Add the player license ids to the output json
  --has-player-ability-commands               Add the player ability commands to the output json
  --include-all-message-events                Include all the message type events (default is only chat type messages)
  --no-json-display                           Do not display the json to the terminal
  -o, --output-directory <output-directory>   Set the directory for the output json file
  -?, -h, --help                              Show help and usage information
```
Returns the parsed data in json format. By default, it is displayed in the terminal. When `--output-directory` is set, it is also saved to a file.

The json file is named after the replay file, with a `.json` extension. The output directory is created if it does not exist.

If `--replay-path` is a directory, every `.StormReplay` file in it and its subdirectories is parsed, and when `--output-directory` is set, each one gets its own json file. Setting `--no-json-display` is recommended in this case.

#### Parsing options
These options decide what is parsed from the replay. Turning one off makes parsing faster and use less memory, but the data that comes from it will be empty, `null`, or `false` in the json.

| Option | Data that is empty, `null`, or `false` when set to `false` |
|---|---|
| `--parse-message-events` | `Messages` |
| `--parse-tracker-events` | `TrackerEvents`, `DraftPicks`, `TeamFinalLevel`, `TeamLevels`, `TeamXPBreakdown`, `MapInfo.MapId`, and each player's `ScoreResult`, `MatchAwards`, `PlayerHero.HeroUnitId`, and the `TalentNameId` of their `HeroTalents` |
| `--parse-tracker-unit-events` | The unit events in `TrackerEvents` (unit born, died, revived, owner change, type change, init, done, and positions). No other data comes from them. Has no effect if `--parse-tracker-events` is `false`. |
| `--parse-game-events` | `GameEvents`, `TeamChatMessages`, and each player's `Disconnects`, `AbilityCommands`, `IsPlatformMac`, and the `TalentSlotId` and `Timestamp` of their `HeroTalents` |
| `--keep-game-events` | Only `GameEvents`. The game events are still parsed for the rest of the data that comes from them. Has no effect if `--parse-game-events` is `false`, or without `--has-game-events`, as the game events are then never kept. |

The game events take most of the time and memory of a parse. If the `GameEvents` list is not needed, leave out `--has-game-events` rather than using `--parse-game-events false`, because it still keeps the talents, disconnects, ability commands, and team chat messages.

#### Output options
These options decide what is added to the json. They are off by default because the data can be large.

| Option | What is added |
|---|---|
| `--has-tracker-events` | `TrackerEvents`. Requires `--parse-tracker-events`. |
| `--has-game-events` | `GameEvents`. Requires `--parse-game-events` and `--keep-game-events`. |
| `--has-license-catalog` | `LicenseIdCatalog`, a sorted list of every license id in the replay's build. It is the same for all replays of the same build. |
| `--has-player-license-ids` | Each player's `LicenseIds`. |
| `--has-player-ability-commands` | Each player's `AbilityCommands`. Requires `--parse-game-events`, but not `--keep-game-events`. |
| `--include-all-message-events` | All message types in `Messages` (`sChatMessage`, `sPingMessage`, `sLoadingProgressMessage`, `sServerPingMessage`, `sReconnectNotifyMessage`, and `sPlayerAnnounceMessage`). By default, only `sChatMessage` is kept. |

#### License ids
A license is for a hero, skin, mount, announcer, or other content. A player's `LicenseIds` are not only the content the player owns; they also include the free-to-play heroes, even the ones that need an account level the player has not reached yet.

The license data is only parsed when `--has-license-catalog` or `--has-player-license-ids` is set. Without either option, `LicenseIdCatalog` is `null` and each player's `LicenseIds` is empty.

When either option is set, each player's `PortraitLicenseId` is also set. It is `null` for portraits that do not have a license, which are mostly progression and achievement portraits. `PortraitUnlockableId` does not need either option and can be used for those portraits instead.

#### Ability commands
A player's `AbilityCommands` are the abilities the player used, in the order they were used. Commands without an ability, such as moving, are not included. They also include the abilities of units the player controls that are not their hero, such as a vehicle. Computer players do not have any.

Each ability command has:
- `AbilLink`, the index of the ability. It is not an id: the game gives each ability an index when it loads the game data, so the same index can be a different ability in a different build.
- `AbilCmdIndex`, the index of the ability's command. Most abilities only have one command, so it is usually `0`. Abilities with more than one command, such as a toggled ability's on and off, use the other indexes.
- `Timestamp`, the time the command was issued.

#### Map document id
`MapInfo.DocumentId` and `MapInfo.DocumentRegion` are the Battle.net document id of the map and the region of that document. Together they identify the map. The document id stays the same across builds, but the same map has a different document id in each region, and the document ids of PTR maps are not stable. `get-pregame-json` has them as well.

#### Examples
Faster parse that leaves out the unit tracker events and the game events list, but keeps the rest of the data.
```
dotnet-heroes-decode get-json --replay-path "C:\ReplayFiles\2020-08-07 15.33.52 Lost Cavern.StormReplay" --parse-tracker-unit-events false --keep-game-events false
```

Saves the json of every replay in a directory, with the tracker events and game events added.
```
dotnet-heroes-decode get-json --replay-path "C:\ReplayFiles" --has-tracker-events --has-game-events --no-json-display --output-directory "C:\JsonOutput"
```

Adds the license catalog and the players' license ids to the json.
```
dotnet-heroes-decode get-json --replay-path "C:\ReplayFiles\2020-08-07 15.33.52 Lost Cavern.StormReplay" --has-license-catalog --has-player-license-ids
```

#### Example json
The [example json output file](https://github.com/HeroesToolChest/HeroesDecode/blob/main/JsonOutput/replay.json) is from a Storm League replay and was generated with the default options:
- parse-message-events (true)
- parse-tracker-events (true)
- parse-tracker-unit-events (true)
- parse-game-events (true)
- keep-game-events (true)
- has-tracker-events (false)
- has-game-events (false)
- has-license-catalog (false)
- has-player-license-ids (false)
- has-player-ability-commands (false)
- include-all-message-events (false)

The player names, battletags, toon ids, and shortcut ids were replaced, and the chat messages in `Messages` and `TeamChatMessages` were taken out.

### get-pregame-json
```
Description:
  Get the data from the replay battlelobby as json

Usage:
  dotnet-heroes-decode get-pregame-json [options]

Options:
  -p, --battlelobby-path <battlelobby-path> (REQUIRED)  File path of a Heroes of the Storm .battlelobby file or a directory
  --has-license-catalog                                 Add the license catalog to the output json
  --has-player-license-ids                              Add the player license ids to the output json
  --no-json-display                                     Do not display the json to the terminal
  -o, --output-directory <output-directory>             Set the directory for the output json file
  -?, -h, --help                                        Show help and usage information
```
Parses a `replay.server.battlelobby` file and returns the parsed data in json format. By default, it is displayed in the terminal. When `--output-directory` is set, it is also saved to a file.

The json file is named after the battlelobby file, with a `.json` extension (`replay.server.json`). The output directory is created if it does not exist.

If `--battlelobby-path` is a directory, the `replay.server.battlelobby` file in that directory is parsed, the same as the `pregame` command.

The `--has-license-catalog` and `--has-player-license-ids` options work the same as they do for `get-json`, and add `LicenseIdCatalog` and each player's `LicenseIds` to the json. They are described in [License ids](#license-ids).

Example command to save the json with the license data.
```
dotnet-heroes-decode get-pregame-json --battlelobby-path "C:\Users\<USER>\AppData\Local\Temp\Heroes of the Storm\TempWriteReplayP1\replay.server.battlelobby" --has-license-catalog --has-player-license-ids --output-directory "C:\JsonOutput"
```

The [example json output file](https://github.com/HeroesToolChest/HeroesDecode/blob/main/JsonOutput/replay-pregame-battlelobby.json) is from the `replay.server.battlelobby` file of the same match as the `get-json` example and was generated with the default options. The player names, battletags, toon ids, and shortcut ids were replaced in the same way.

## Exit codes
The exit codes are the same for all commands.

| Exit code | Meaning |
|---|---|
| `0` | All files were parsed. |
| `1` | A file or directory was not found, a directory has no files to parse, a file could not be parsed (a result of `Exception`), or the command line options are not valid. |

If `--replay-path` is a directory, the exit code is `1` if any of the replays could not be parsed. The rest of the replays are still parsed.

A replay that was parsed but is not a regular completed game, such as one with a result of `Incomplete` or `TryMeMode`, has an exit code of `0`.

## Developing
To build and compile the code, it is recommended to use the latest version of [Visual Studio 2026 or Visual Studio Code](https://visualstudio.microsoft.com/downloads/).

Another option is to use the dotnet CLI tools from the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

## License
[MIT license](https://github.com/HeroesToolChest/HeroesDecode/blob/main/LICENSE)
