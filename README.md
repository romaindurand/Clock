# Clock

Clock shows Valheim's world time at the top of the HUD, with a sun during the day and a moon at night. The timer starts at `00:00` at dawn and reaches `21:00` at dusk. The clock also appears in no-map worlds.

## Installation

Install Clock in your Valheim mod manager and launch the modded game. To install manually, install BepInExPack Valheim first and place `Clock.dll` in `BepInEx/plugins/Clock/`. Clock runs on the client.

## Building a package

With the .NET 10 SDK and Python 3 installed, set `VALHEIM_DIR` to the game folder and `BEPINEX_DIR` to the BepInEx folder. Run `make package` to build, run the tests, and create a checked ZIP under `dist/`.
