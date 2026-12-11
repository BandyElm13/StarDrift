# StarDrift

After a catastrophic defeat that shattered your world, you set out on a perilous journey across distant galaxies. Scavenge T-Coins from forgotten planets, grow stronger, and assemble a plan to defeat The Dark One — with the loyal support of your faithful companion, Humphrey, by your side.

A single-player first-person platformer and shooter. Neutralize enemies, ride Launch Stars, and reach the exit while gravity keeps changing under your feet.

Unity **6000.3.5f2**, Universal Render Pipeline **17.3.0**.

## Controls

| Action | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Move | WASD or arrow keys | Left stick |
| Look | Mouse | Right stick |
| Jump | Space | South button |
| Sprint | Left Shift | Left stick click |
| Shoot | Left mouse | West button |
| Reload | R | Left shoulder |
| Gravity aim | Hold right mouse | Hold left trigger |
| Gravity shift | E while aiming | North button while aiming |
| Humphrey: controls | 1 | D-pad left |
| Humphrey: gravity hint | 2 | D-pad right |
| Clear Humphrey's line | 0 | D-pad down |
| Pause | Escape | Start |
| Return to hub | H | Select |

Gravity snaps to the nearest world axis you are facing: forward, back, left, right, up, or down. Floors relative to the current "down" pick up a faint rim so you can see what is walkable.

Pause opens Resume, Settings, Restart Level, Hub, and Main Menu. Settings cover master, music, and SFX volume, mouse sensitivity, invert Y, field of view, fullscreen, quality, screen shake, post-processing, damage numbers, and hold-to-fire. Jump, sprint, reload, gravity shift, and pause can be rebound there.

## How a run works

1. **StarDrift Menu** — Begin, Settings, Exit.
2. **tutorial-Part1** and **tutorial-Part2** — movement, the gun, and Humphrey.
3. **StarDriftHub** — portals open by lifetime T-Coins: Level 1 at 1, Level 2 at 4, Level 3 at 7, Level 4 at 10, Level 5 at 13, Level 6 at 16, and the final gate at 19. Spending coins on upgrades does not lower that total.
4. Each level menu offers **Standard**, **Timed**, and **Dare Devil** (1 HP).
5. Finish a level through its portal to see time, coins, and deaths, then continue.
6. **LevelFinal** — The Dark Lord. **EndCredits** after the journey. Escape skips the credits.

Death screens offer Retry Level, Hub, and Main Menu.

Hub upgrades (3 spendable T-Coins each): more max health, a larger magazine, more gun damage, and a faster heal from Humphrey. Dare Devil stays at 1 HP.

Progress is saved to `stardrift-save.json` in the game's persistent data folder: coins, which coins were collected, cleared variants, best times, deaths, upgrades, and settings.

## Project layout

- `Assets/Scripts/Player` — movement, gravity, gun, health, inventory
- `Assets/Scripts/Enemies` — ground, flying, and key carriers
- `Assets/Scripts/Bosses` — shared boss controller, level bosses, The Dark Lord
- `Assets/Scripts/Companion` — Humphrey
- `Assets/Scripts/World` — coins, keys, doors, platforms, Launch Stars, hazards, hub gates
- `Assets/Scripts/UI` — menus, HUD, timer, credits, results
- `Assets/Scripts/Systems` — save, input, audio buses, scene flow
- `Assets/Scripts/VFX` — particles, camera feel, gravity-warp renderer feature
- `Assets/Shaders` — storybook-space shaders
- `Assets/Materials/Palette` — the original flat colors, now on `StarDrift/GravitySurface`
- `Assets/Art` — building blocks, images, skyboxes, space background, textures
- `Assets/Audio` — the original music and sound effects
- `Assets/Prefabs` — characters, guns, pickups, portals
- `Assets/Scenes` — menu, tutorials, hub, levels 1–6, final, death, credits

## Shaders

All of these are hand-written URP HLSL:

- `StarDrift/GravityShiftSkybox` — drifting stars, nebula, a distant planet, and gravity ribbons. A shock ripples across the sky when gravity changes.
- `StarDrift/GravitySurface` — flat color with triplanar panel lines and a fresnel rim that marks floors, walls, and ceilings for the current gravity. Spawning platforms can flash a hologram scan.
- `StarDrift/PortalSwirl` — the purple portals and the level-exit Nether portal.
- `StarDrift/EnergyPickup` — T-Coins, keys, Launch Stars, and the tutorial gun.
- `StarDrift/HitFlash` — hit flash and dissolve. Enemies drive the same properties on `GravitySurface`.
- `StarDrift/GravityWarp` — fullscreen radial warp and chromatic pulse on a gravity shift, a red vignette at low health, stretch while sprinting or launching, a red grade on Dare Devil, and a fade on death.

The default volume uses bloom, ACES tonemapping, a light vignette, a cool grade, and a little film grain. Gameplay cameras render post-processing.

## Audio

`AudioBus` routes every source through Master, Music, and SFX. Scene music crossfades when you change scenes. Footsteps use `Walking.mp3`. Gunshot and reload clips are unchanged.

Jump, land, gravity shift, coin, key, door, hits, deaths, hurt, boss roar, Launch Star, portal, UI clicks, timer ticks, heal, and the low-health heartbeat are short tones synthesized in `AudioBus`. They are original and generated in code, so they do not add a third-party license. The music tracks already in `Assets/Audio` are the ones credited in the end roll:

- Programmer: Tyler Harvey
- Music: Super Mario Galaxy, Black Clover
- Play testers: Steal (alias), Fent (alias)

## Overhaul notes

Movement now accelerates, keeps some air control, and has coyote time, jump buffering, and a shorter hop if you release Space early. Gravity shifts ease into place with a camera roll, a ground shockwave, and a short cooldown. Shooting destroys bullets on the first hit, respects lifetime, and tags player shots separately from enemy shots. Ground enemies steer with their NavMeshAgent when they are on the mesh, and keep a gravity-aware fallback when you are standing on a wall or ceiling. Bosses share one controller: Level 4 charges, Level 5 slams and calls tanks, Level 6 sprays patterns and flying support, and The Dark Lord turns gravity against you. Humphrey follows the current up-vector, heals with a visible spark, and the gravity hint now says Right Mouse.

Play mode was not run in the Unity editor on the machine that prepared this branch, so scene flow, shader compile, and feel still need a pass in Unity 6000.3.5f2.
