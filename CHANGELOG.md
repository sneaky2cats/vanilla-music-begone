# Changelog

## 1.4.1 - 2026-12-07

- Rename the four music settings from “Skip” to “Disable”.

## 1.4.0 - 2026-12-07

- Skip selected Core and DLC tracks during song selection, including Anomaly and Odyssey event sequences when the event setting is enabled.
- Skip menu and credits playback directly and remove the shared silent OGG.
- Rename the music toggles to “Skip” while keeping their saved values and defaults.

## 1.3.0 - 2026-12-01

- Added “Play tension songs in every threat” (on by default). Active hostile threats, including small raids and mad animals, now enable danger music without changing the storyteller danger rating.
- Uses RimWorld's active-threat checks and refreshes at most once per 60 game ticks. Normal danger music and the debug override remain effective when the option is off.
- Added Harmony as a required dependency. The patch is included in the existing VanillaMusicBegone DLL.
- Excluded intermediate build files and debug symbols from version control and deployment; the runtime DLL and source remain included.

## 1.2.1 - 2026-11-26

- Fixed a startup error on the main menu: the mod no longer calls `Find.MusicManagerPlay` unless a `Root_Play` session is active.

## 1.2.0 - 2026-11-25

- Reorganized the settings into four toggles:
  - Silence base game music (default on)
  - Silence DLC music (default on)
  - Silence event music (default off)
  - Silence menu and credits music (default on)
- The DLC toggle covers random-pool songs from all official DLCs. Event/cue sequences are controlled only by the event toggle, so Anomaly/Odyssey cues still play by default.
- No separate Ideology or Biotech toggle: Ideology's only song is a credits song (covered by menu/credits) and Biotech has no songs.

## 1.1.1 - 2026-11-25

- Set the single combined menu/credits toggle to ON by default, so menu and credits songs are silenced along with random-pool music.
- Kept it as one combined toggle. Only the Anomaly/Odyssey event/cue toggles remain OFF by default.

## 1.1.0 - 2026-11-25

- Added an in-game settings page ("Vanilla Music Begone") with toggles:
  - Silence Core music (default on)
  - Silence Royalty music (default on)
  - Silence Odyssey music (default on)
  - Silence Anomaly event music (default off)
  - Silence Odyssey event music (default off)
  - Silence menu and credits music (default off in 1.1.0; default on from 1.1.1)
- Reworked silencing from unconditional `.ogg` path overrides to runtime `SongDef.clip` swapping, so toggles work in both directions.
- Removed the old silent audio files that shadowed vanilla tracks, including the baked `Assets.zip` entry-song override.
- Added one private silent clip at `Sounds/Songs/Silence/Silence.ogg`, used only when a toggle is enabled.
- Event/cue songs are grouped by DLC: Anomaly sequences (`HorrorRelax`, `HorrorTension`, `HorrorMonolithAdvanced`, `HorrorCombat`, `MetalHell`, `CorpseAttack`) and Odyssey sequences (`OrbitalRelax`, `OrbitalCombat`).
- Defaults preserve the original mod's behaviour: random-pool music silent; Anomaly/Odyssey event music and credits still audible.
- Added `Source/` project and `Assemblies/VanillaMusicBegone.dll`, compiled against RimWorld 1.6 references and intended for both 1.6 and 1.7.

## 1.0.0

- Initial audio-only release: vanilla random-pool and menu tracks replaced with silent clips at the same asset paths.
