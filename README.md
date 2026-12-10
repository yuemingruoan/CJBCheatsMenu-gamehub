# CJB Cheats Menu (GameHub Edition)

Full-featured Stardew-styled in-game cheats menu for **Stardew Valley 1.6.15**, built natively on the **GameHub Mod Runtime (`GameHub.ModRuntime`)** with zero SMAPI dependencies.

Inspired by [CJBok / Pathoschild's CJB Cheats Menu](https://github.com/CJBok/SDV-Mods) (MIT).

## Controls

- **Keyboard**: Press `P` (configurable via `config.json`) during gameplay to open or close the Cheats Menu. Use `Q`/`E` or `Left`/`Right` to switch tabs, `ESC` to close.
- **Gamepad**: Hold `RightShoulder (RB)` + press `Y` (`ControllerY`) to open or close the Cheats Menu. Use `LB`/`RB` to switch tabs, `B` to close.
- **Console**: `cjb_cheats` toggles the menu.

## Tabs & Cheats

1. **Player**: Infinite Health, Infinite Stamina, Movement Speed Boost (`0`..`+10` via Stardew 1.6 `BuffManager`), Max Daily Luck (`+10` luck buff + max daily fortune), Instant Catch in fishing minigame, `+10,000g` and `+100,000g` buttons.
2. **Farm**: Auto-Water All Crops (continuous + instant button, including greenhouse & garden pots), Auto-Feed Animals (fills troughs & fullness across all coops/barns), Harvest With Scythe, Instant Grow All Crops, Instant Grow All Trees (wild & fruit trees).
3. **Time**: Freeze Time Everywhere, Freeze Time Indoors Only, `-1 Hour` / `+1 Hour`, presets for Morning (6:00 AM), Noon (12:00 PM), Evening (6:00 PM), and Night (10:00 PM).
4. **Warps**: Instant warps to Farm, Pelican Town, Beach, Mountain, The Mines, Calico Desert, Ginger Island, Cindersap Forest, Secret Woods, and The Sewers.
5. **Weather**: Live display of today's & tomorrow's weather for the active location context (Valley / Ginger Island) and buttons to set tomorrow's weather to Sunny, Rain, Storm, Snow, Windy/Debris, or Green Rain.

## Building

```powershell
dotnet build src/CJBCheatsMenu.csproj -c Release -m
```

Output assembly: `CJBCheatsMenu.ghmod.dll` (`net6.0`, implementing `GameHub.ModRuntime.IGameHubMod`).

## License

MIT License — see [LICENSE](LICENSE). Credits CJBok, Pathoschild, and GameHub Mod Adaptation Contributors.
