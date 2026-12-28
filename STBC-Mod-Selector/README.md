# STBC Mod Selector: source code

This is the full source of `STBC Mod Selector.exe`, the optional file of [STBC - Beyond mod](https://github.com/renanozone22/STBC-Beyond-mod) for Star Trek Bridge Crew. It asks which mod to load each time you start the game: STBC - Beyond, Bridge Crew Revival or Vanilla (no mods).

To install and use it, see the `README.txt` inside `STBC-Mod-Selector.zip`, on the [Releases page](https://github.com/renanozone22/STBC-Beyond-mod/releases/latest).

## What it does

- Shows a small window with the three choices.
- Keeps each mod in its own BepInEx folder and renames them, so the chosen one is called `BepInEx` (the others wait as `BepInEx.beyond` or `BepInEx.revival`).
- For Vanilla, renames `winhttp.dll` (the BepInEx loader) to `winhttp.dll.off`.
- Repairs the few lines in `doorstop_config.ini` and `BepInEx.cfg` that each mod needs.
- Starts the game, through Steam or directly, and waits for it to close.

It only changes files inside the game folder, and its settings and log stay in the `ModSelector` folder there. It has no network code, does not touch the Windows registry and does not ask for administrator rights.

## How to build

You need Windows 10 or 11 and the [.NET SDK](https://dotnet.microsoft.com/download). The .NET Framework 4 it runs on is already part of Windows.

1. Download this folder.
2. Run `build.cmd`.
3. The program is created as `out\STBC Mod Selector.exe` (25,088 bytes).

Apart from the build date and the module ID that the compiler writes on every build, the result is the same as the released file, version 0.5.0:

```
SHA-256  78b20c54793ed76bc8b00845565fde646747e5d183cef26532576b0041929dad
```

The code comments and the log are in Portuguese.

## Files

| File | Contents |
|---|---|
| `Program.cs` | Start-up, command line options, settings and starting the game |
| `Installation.cs` | Switching the BepInEx folders and repairing the settings files |
| `SelectorForm.cs` | The window |
| `build.cmd` | Build script |
