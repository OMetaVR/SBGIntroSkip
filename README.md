# SBG Intro Skip

A BepInEx mod for Super Battle Golf that skips the startup intro and opens the main menu right away. You no longer have to hold a button to skip it. I love the devs but the intro started getting repetative.

## Install

Install with a Thunderstore mod manager (r2modman, Gale, etc.). It pulls in `BepInExPack` automatically.

To install manually, set up [BepInExPack](https://thunderstore.io/c/super-battle-golf/p/BepInEx/BepInExPack/), then put `SBGIntroSkip.dll` in `BepInEx/plugins/`.

On Linux/Steam Deck through Proton, add this launch option so BepInEx loads:

```
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

## Config

`BepInEx/config/com.ometavr.sbgintroskip.cfg`

| Setting | Default | What it does |
| --- | --- | --- |
| `SkipIntro` | `true` | Skip the animated intro before the main menu. |

The Unity splash screen can't be skipped, but it only shows while the game is still loading, so it doesn't delay the menu.

## Building

```bash
dotnet build SBGIntroSkip.csproj -c Release
# point at a different install with:
dotnet build SBGIntroSkip.csproj -c Release -p:GameDir="/path/to/Super Battle Golf"
```

The build references `BepInEx/core` and `Super Battle Golf_Data/Managed` from the game folder.
