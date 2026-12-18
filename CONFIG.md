# Quiet Traps settings

Settings live in `BepInEx\config\com.dev.survivallog.quiettraps.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. If a trap already holds a catch when you change a setting, its sound only changes after you load a save. Delete the file to get the defaults back.

## Mute

Each setting mutes one trap sound while it is `true`.

| Setting | Default | What it mutes |
| --- | --- | --- |
| `LiveCaptureCage` | `true` | Live Capture Cage |
| `SimpleBirdNet` | `true` | Simple Bird Net |
| `OtherTraps` | `true` | Simple Mousetrap, Iron Animal Trap and Auto Trap Cage. The game gives all three the same sound, so they share one setting. This setting also mutes the Iron Animal Trap's rattle. |
| `TrapPanel` | `false` | The squeak you hear when you open the trap panel on a trap holding a rat or mouse, and when you take the rat or mouse out. Rats around the house still squeak. |

## Diagnostics

| Setting | Default | What it does |
| --- | --- | --- |
| `LogSounds` | `false` | Writes the first three times each sound plays to `BepInEx\quiet-traps.log`, with the time. Sounds this mod muted are marked `(muted)`. Turn it on to find a trap sound that still plays: look for a sound with `xianjing` in its name that is not marked `(muted)`. Each game start adds its sounds below a `===== Quiet Traps` line. When the file passes 1 MB, it is renamed to `quiet-traps.log.1` and a new one starts. |
