# Building and running the mods on macOS

> **Status: experimental.** The mods load in the Mac game on Apple silicon, but only with a patched MelonLoader. Nine of them have been used in normal play. See [what has been tested](#what-has-been-tested).

## Requirements

- **Idle Slayer from Steam.** The App Store version is an iPhone and iPad app, and MelonLoader cannot load into it.
- **MelonLoader 0.7.5 with the Apple silicon patch, and the core mod (`IdleSlayerMods.Common`).** Follow the [macOS guide in the core mod's fork](https://github.com/JonathanSaraco/Idle-Slayer-Mods/blob/macos-port/macos/README.md). It covers both, and the Steam launch option.
- **[.NET SDK](https://dotnet.microsoft.com/download)** 8 or later. The core mod needs version 10.

Start the game once with MelonLoader and the core mod installed before you build. The build uses the DLLs that MelonLoader generates in the game folder.

## Build and install

Back up your save and close the game. Then build one mod at a time from the root of this repository:

```bash
dotnet build PerfectChestHunter/PerfectChestHunter.csproj -c Release
```

The build copies the mod into the game's `Mods` folder. Delete the DLL from there to uninstall it.

| Option | Effect |
|---|---|
| `-p:InstallMod=false` | Build without copying the mod into the game |
| `-p:IdleSlayerGameDir="/path/to/Idle Slayer"` | Use a game folder other than Steam's default |

The macOS settings are in `Directory.Build.targets`. They apply only when building on macOS, so Windows builds are unchanged.

## What has been tested

Tested on one Apple silicon Mac with macOS 27.2.1 and Idle Slayer 7.4.4 from Steam. "Loads" means that the game reached the title screen with the mod installed.

| Mod | Builds | Loads |
|---|---|---|
| ArmoryManager, AutoAscend, AutoAscendingHeights, AutoRageMode, BetterUpgrades, BonusStageCompleterLocal, BonusStageQuestCompleter, Enhanced_Quests, Enhanced_Quests_Local, ExperimentalMods, HawkTuah, MinionSender, PerfectChestHunter, QualityOfLifeMods | Yes | Yes |
| AutoJumpMod | Yes | Yes, but one hook is skipped (see below) |
| NoSyncGameLoad | Yes | Not tested, because it conflicts with the core mod |
| NoSpecialBoxesMode | No, its `ConfigFile.cs` is not in the repository | No |

These have also been used together in normal play, with no mod errors in the log of the longest session: AutoAscendingHeights, AutoJumpMod, AutoRageMode, BetterUpgrades, BonusStageCompleterLocal, BonusStageQuestCompleter, HawkTuah, PerfectChestHunter and QualityOfLifeMods. Not every feature of each mod was checked.

Not tested: gameplay with the other mods, and Intel Macs.

**AutoJumpMod:** the hook on the end of a horde is refused on Apple silicon, because that game function is too short to patch. The hook is only used in the author's custom build mode.
