# Changelog

## 0.2.0

- Ported to BepInEx 5. MelonLoader isn't available in the Super Battle Golf Thunderstore community, so mod managers couldn't install the old dependency (#2).
- Fixed the intro no longer being skipped on current game versions (#1). The game moved lobby joins from Steam to EOS and made the main menu intro async, which broke 0.1.0.
- The intro is now cancelled in the same frame it would start, so no frame of it is shown. The game holds its loading colour until settings finish loading, then opens the menu.
- The Unity splash screen still can't be skipped. It plays while the game loads, so it doesn't delay the menu.

## 0.1.0

- Initial release.
- Skips the main menu intro scene in Super Battle Golf. Sadly cannot skip splash screens through melon loader.
