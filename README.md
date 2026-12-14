# STBC - Beyond mod

A mod for **Star Trek Bridge Crew** (PC). It adds new battle modes, Kelvin-era starships, the bridge of the Kelvin Enterprise, a new main menu and many gameplay additions. It is built on [BepInEx 5](https://github.com/BepInEx/BepInEx).

**Version 0.3.0, test version (2026-12-13).** [Download from the Releases page](https://github.com/renanozone22/STBC-Beyond-mod/releases/latest).

> [!WARNING]
> **Never tested in VR or in multiplayer.** The mod is developed and played on PC, without VR, solo, on the USS Aegis bridge. It may work elsewhere, or it may not. If you try it, in VR, in multiplayer or just on your own PC, I would be very happy to receive your feedback: please [open an issue](https://github.com/renanozone22/STBC-Beyond-mod/issues).

## What's new in v0.3.0

Items marked *(untested)* are new and have not yet been tried in a real game by the author.

- Kelvin bridge damage: sparks, fires, flickering lights, dead screens and breaking panels as the hull drops, like the Aegis bridge.
- Crew casualties on the Aegis and Kelvin bridges (mod battle modes only), with screams and bodies falling; you can take over a knocked-out officer's station.
- Aegis DSS: with the tactical officer down, the helm and engineering DSS get a TACTICAL page (phasers, torpedoes, shields).
- Hull breach on the bridge *(untested)*: rare, at 10% hull or less; crew pulled into space, then an emergency force field and computer warnings.
- STARBASE ASSAULT reworked: a first defense line with reinforcements, then a Klingon flagship and two warbirds, then the outpost's own weapons.
- STARBASE ASSAULT: allies now really focus the outpost on order, and the outpost fires its flagship's green Klingon disruptor.
- The Klingon Warbird is now Klingon (IKS names) in every mode, also as a DUEL opponent and WAVES boss.
- Klingon Flagship rebalanced: tougher, longer range, 270-degree arc with a blind spot aft *(first tests)*.
- Kelvin captain's chair: MONITOR button shows the viewscreen modes (target, exterior, magnify) on the right monitor *(untested)*.
- Kelvin captain's chair: performance fix for the MONITOR button *(untested)*.
- Computer voice announces allied ships by name: "U.S.S. Newton has arrived" / "has been destroyed" *(untested)*.
- WAVES distress call packages are named by ship class, e.g. LIGHT CRUISER *(untested)*.
- USS Baldwin shows its own hologram on the map, in engineering and in the briefing room *(untested)*.
- New sounds in the Sounds folder: crew screams, hull breach wind and the computer voice (credits in CREDITS.md).

**Updating from 0.2.0:** copy the new package over the old one (the new `Sounds` folder must go in too). To get the new defaults, delete `BepInEx\config\com.spacesimulation.mod.cfg` with the game closed (it is created again on the next start).

## New in 0.2.0

- **DUEL:** each opponent has its own deadline for the time bonus; the USS Vengeance drops out of warp closer and hits less hard; the opponents scale with your ship's class (escort 0.6 up to battleship 1.35, `[Duel] ClassScale`).
- **Bridge window:** your own ship's hull no longer turns into a void when you look through the Aegis viewscreen or the Kelvin windows from the side, and space fills the whole window (no more white "projection screen" around it).
- **Kelvin bridge:** no more test key, it only turns on by itself on the ships listed below; the Newton, Raleigh, Huxley, Saladin and Mayflower no longer show a hole in the middle of the saucer through the windows.

## What's new

### Game modes

A new game type, **SIMULATIONS**, in the briefing room, with five battle modes:

| Mode | What you do |
| --- | --- |
| **FLEET BATTLE** | Your fleet against an enemy fleet. The mission ends in victory or defeat when one side is destroyed. |
| **WAVES** | Survive waves of ever stronger enemies, with boss waves, points per kill and distress calls that buy allied reinforcements. In a space station area, you also defend the starbase. |
| **CONVOY** | Escort freighters between regions of the star system, with impulse jumps between them and ambushes along the way. |
| **STARBASE ASSAULT** *(experimental)* | Attack an enemy base protected by shield generators, a garrison and reinforcements. |
| **DUEL** *(experimental)* | Five one-on-one duels, from the Bird of Prey to the Vengeance, with points and a record. |

- **FLEET OPS / BATTLE OPS** in the briefing room: pick your ship's hull, the allied and enemy fleets, the star system and the map area.
- **Operations officer:** Selina, the crew member standing at the back of the bridge. Click her to open the mode menu: points and distress calls in WAVES, the convoy in CONVOY, fleet orders in STARBASE ASSAULT, the next duel in DUEL.

### Ships

- **New ships**, as your own ship and as allies or enemies: Enterprise (2009), Enterprise refit (Star Trek Beyond), Enterprise-A (Constitution Refit A) and USS Vengeance.
- **Kelvin-era ships built from parts of the game's own ships:** USS Newton, USS Armstrong, USS Mayflower (with phaser turrets that rise on red alert), USS Nimitz (a battleship with turrets) and USS Baldwin (a scout).
- The classic Raleigh gets the Newton-class hull, also on the Raleighs the game creates in its own missions.
- The bridge panel shows the silhouette and art of the ship you chose.
- With the Vengeance as your ship, the Aegis bridge goes dark and the crew wears the black uniform, as in the film.

### Kelvin bridge (test version)

The bridge of the Enterprise from the 2009 films onward, in place of the Aegis bridge: helm, tactical, engineering and the captain's chair, three windows with a HUD, red alert lighting and animated screens.

- It turns on by itself at the start of a mission when your ship is the Huxley, Saladin, Raleigh, Newton, Armstrong, Mayflower or Nimitz.
- It is the heaviest part of the mod: the first build reads about 400 MB of models and textures, and the screen stays black for a few seconds.

### Main menu

The station in the main menu now shows the mod's ships docked: the Enterprise refit (Beyond) in place of the Enterprise-D, the Saladin in place of the Constitution, and the Mayflower, Baldwin, Newton, Armstrong and Nimitz at the other docks.

### Gameplay

- Bridge damage and casualties on both bridges (see New in 0.3.0).
- Power and repair by ship class, maximum power for phasers and shields, and automatic engineering.
- Extra orders in the captain's menu (Bravo-Six, Delta-Five), wreckage of destroyed ships, a free camera (**F4**) and a third-person view (**F5**; **Space** exits).
- **Ongoing Voyages defense missions:** voice lines and music from the game that never played (a Klingon commander, distress calls, allied ships), enemies waiting on arrival, a reinforcing Flagship and fixes for bugs in the original missions.

## Requirements

- Star Trek Bridge Crew for PC (Steam), up to date.
- Windows 10 or 11, 64-bit.
- Optional: **The Next Generation** DLC. Some of the new lines in the defense missions are in the DLC's audio; without it, those lines are silent.
- Do not install it together with the **Bridge Crew Revival** mod: its installer replaces the BepInEx entry point, and this mod stops loading.

## Installation

1. Download `STBC-Beyond-mod_v0.3.0.zip` from the [Releases page](https://github.com/renanozone22/STBC-Beyond-mod/releases/latest) and extract it.
2. Close the game.
3. Open the game folder: in Steam, right-click **Star Trek Bridge Crew > Manage > Browse local files**. It is the folder that contains `stbc.exe`.
4. Copy **everything** inside the package's `Game folder` into it, and accept merging the folders. In the end, next to `stbc.exe` you should have:
   ```
   winhttp.dll
   doorstop_config.ini
   BepInEx\   (with core, patchers and plugins inside)
   ```
   Already have BepInEx 5 in this game? Copy only `BepInEx\plugins\SpaceSimulation_Mod` and `BepInEx\patchers\SpaceSimulation_Mod`.
5. Start the game from Steam as usual. The first start with the mod takes a little longer.
6. To check that it worked: the briefing room shows **SIMULATIONS** and **FLEET OPS**, and `BepInEx\LogOutput.log` has the line `SpaceSimulation_Mod 0.3.0 carregado` ("loaded").

The mod's files and folders are named `SpaceSimulation_Mod`, its internal name.

## Configuration

`BepInEx\config\com.spacesimulation.mod.cfg` is created the first time the game starts with the mod. Each option has its explanation right above it (in Portuguese). Edit it only with the game closed; delete it to go back to the defaults.

Some useful options:

- `[Missions]` `Voices`, `Music`, `WelcomeCommitteeChance`, `SurrenderChance`, `FlagshipChance`: what changes in the defense missions.
- `[KelvinBridge]` `AutoHulls` (the ships that turn the Kelvin bridge on) and `Auto = false` (turns off the automatic start).
- `[MainMenu]` `Ships = false`: the main menu goes back to the game's own.
- `[Diagnostics]`: logs to track down problems (off by default).

## Uninstall

- The mod only: delete `BepInEx\plugins\SpaceSimulation_Mod` and `BepInEx\patchers\SpaceSimulation_Mod`.
- All of BepInEx: also delete `winhttp.dll`, `doorstop_config.ini` and the `BepInEx` folder.
- If the game behaves oddly: in Steam, right-click the game > **Properties > Installed Files > Verify integrity of game files**.

## Troubleshooting

- **The mod does not show up:** check that `winhttp.dll` is in the same folder as `stbc.exe` and open `BepInEx\LogOutput.log`. If the log does not exist, BepInEx did not load.
- **The game restarts through Ubisoft Connect:** the mod already handles this (the file in `BepInEx\patchers`).
- **Antivirus:** some flag BepInEx's `winhttp.dll` by mistake. It is the BepInEx loader.

## Known limitations

- Never tested in VR or in multiplayer.
- STARBASE ASSAULT and DUEL are new and have had little testing.
- The mod's log and the explanations in its config file are in Portuguese.
- Not compatible with the Bridge Crew Revival mod.

## Feedback

Feedback from any test is very welcome. Please [open an issue](https://github.com/renanozone22/STBC-Beyond-mod/issues) and tell me:

- what you were doing (game mode, your ship, the bridge);
- whether you were in VR or on desktop, solo or in multiplayer;
- what happened, and what you expected.

If you can, attach `BepInEx\LogOutput.log` from the game folder.

## Credits

- [BepInEx 5](https://github.com/BepInEx/BepInEx), with HarmonyX, MonoMod, Mono.Cecil and Unity Doorstop, distributed unmodified.
- 3D models from Sketchfab under CC-BY-4.0: Enterprise (2009), Constitution Refit A and USS Vengeance by LoganRolphh; Enterprise refit (Beyond) by megamanzx1.2.spsi.
- The Newton, Armstrong and Mayflower follow the shape of the fan designs by F. Passaro / Meshweaver, and the Nimitz the layout of the Proxima class from Star Trek: Legacy, as reference only.

Full credits, with the license links, are in [CREDITS.md](CREDITS.md) and in the package.

## Disclaimer

Fan-made mod, not affiliated with Paramount, CBS, Ubisoft or Red Storm Entertainment. Star Trek and related marks belong to their owners. The mod uses your installed copy of Star Trek Bridge Crew.
