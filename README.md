# VOID SURVIVOR — Unity / C# edition
A standalone, original 2D top-down roguelike survivor game by Abhiz Gamez.
Designed for a Unity 6 LTS project, using built-in sprite rendering and C#.

## Launch
Extract the ZIP, open the folder containing Assets, Packages and ProjectSettings
with Unity Hub, then press Play. See OPEN_ME_FIRST.txt for the full walkthrough.

## Features
- Two selectable soldiers and two original map backgrounds from the earlier project.
- Automatic ranged/area combat, enemy waves, XP gems, randomized level-up cards.
- Four weapons, six passives, four conditional weapon evolutions.
- Three enemies and four boss arrivals (5, 10, 15, 19 minutes; final encounter
  is advanced to allow time before the 20-minute extraction).
- Boss warning zones, projectiles, hit flashes, damage numbers, camera shake,
  synthesized sound effects and music, settings and pause.
- Offline gold, three permanent upgrade categories and local cumulative stats.
- Fixed 60 Hz simulation and preallocated enemy, bullet, gem and effect pools.

## Architecture
- VoidGame.cs: game states, fixed-step simulation, input, progression and persistence.
- VoidCombat.cs: enemy AI, bosses, weapons, item drops and pooled visual effects.
- VoidPresentation.cs: sprites, camera, synthesized original audio, responsive
  16:9 immediate-mode UI.
- Editor/VoidProjectSetup.cs: auto-opens the included scene and sets build scene.
- Resources/VoidArt: previously supplied VOID SURVIVOR artwork.
- Documentation/QA.md: acceptance checklist and known limitations.

## Scope
This is the standalone Unity migration, not a JavaScript wrapper. The old V11
web application/back end remains a separate project. Unity does not connect to
a database. Offline PlayerPrefs saves are device-local and can be edited by the
player; they must not be used as ranked evidence. A future cloud integration
must use HTTPS API calls with server-side validation.

## Build
After successful Editor test, install Web Build Support via Unity Hub
(Installs > gear > Add modules). In Unity use File > Build Profiles > Web >
Switch Platform, confirm VoidSurvivor scene is included, then Build and Run.
Web build and platform SDK testing are not included here. Browser audio may
require a user click to start, and size/performance are not yet measured.

## License
Existing project MIT license included. Art reused from the user project; original
procedural audio is generated in C#. Confirm original art ownership before
public distribution. No third-party asset packs were added.
