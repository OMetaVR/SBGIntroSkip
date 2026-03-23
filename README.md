# SBG Intro Skip

Simple MelonLoader mod for Super Battle Golf that skips the main menu startup intro and goes straight to an interactive menu. I love the devs but the intro started getting repetative.

GitHub:

- https://github.com/OMetaVR/SBGIntroSkip

Build:

```bash
dotnet build "/home/meta/Documents/blank for t3/SBG Intro Skip/SBGIntroSkip.csproj" -c Release
```

Install:

```bash
cp "/home/meta/Documents/blank for t3/SBG Intro Skip/bin/SBGIntroSkip.dll" "/home/meta/.local/share/Steam/steamapps/common/Super Battle Golf/Mods/"
```

Config:

- MelonPreferences category: `SBGIntroSkip`
- Preference: `SkipIntro` (`true` by default)
