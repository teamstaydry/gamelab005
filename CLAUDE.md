# gamelab_006: project notes for Claude

Unity 6000.6.7f1, URP 17.6, Input System 1.20 (new input only), uGUI + TextMeshPro, AI Navigation 2.0.16.
Single scene: `Assets/Scenes/SampleScene.unity`. Not a git repo. Nothing is committed anywhere.

A small action prototype: **Erika Archer** (player, click-to-move, dives) is chased by a **Mutant** (NavMesh enemy that leaps at her).
Everything is wired together with a **typed event bus** so systems stay decoupled. Keep it that way.

## Golden rules (the user asked for these explicitly)

1. **Systems talk through `EventBus<T>`, not references.** A pickup must not know about the player; the Mutant's attack must not know about Erika's dodge. Publishers publish, listeners filter.
2. **Entities are identified by Unity's built-in `EntityId`** (`gameObject.GetEntityId()`), never by a custom ID class (a custom `GameEntity` class was tried and deliberately scrapped) and never by object reference inside events. Resolve back with `Resources.EntityIdToObject(id)` if truly needed.
3. Who may collect/collide is a **physics-layer decision**, not code.
4. Event structs are `readonly struct : IGameEvent` (no allocations). Add new events to `Assets/Script/Events/GameEvents.cs`.
5. Always subscribe in `OnEnable` and unsubscribe in `OnDisable`.

## Event system (`Assets/Script/Events/`)

- `EventBus.cs`: `EventBus<T>.Subscribe / Unsubscribe / Publish / Clear`. Handlers are iterated backwards (safe to unsubscribe mid-publish), exceptions in one handler are logged and do not stop others. All buses are cleared on `SubsystemRegistration` so stale subscribers do not survive with domain reload disabled.
- `GameEvents.cs`: all events:
  | Event | Fields | Published by |
  |---|---|---|
  | `HealthGainedEvent` | TargetId, Amount, CurrentHealth, MaxHealth | `Health.Heal` |
  | `HealthLostEvent` | TargetId, SourceId (`default` = none), Amount, CurrentHealth, MaxHealth | `Health.TakeDamage` |
  | `PowerUpCollectedEvent` | CollectorId, Type (`PowerUpType`), Position | `PowerUpPickup` |
  | `AttackStartedEvent` | AttackerId, TargetId, AttackerPosition, LandingPosition, ImpactTime | `ChaseAndAttack` (start of attack) |
  | `AttackLandedEvent` | AttackerId, TargetId, Position, Hit | `ChaseAndAttack` (touchdown) |
- `EventLogger.cs`: debug listener, logs health and power-up events to the Console (on Erika).

## Scripts (`Assets/Script/`)

| Script | On | What it does |
|---|---|---|
| `Health.cs` | Erika, Mutant | HP; `TakeDamage(amount, EntityId source = default)`, `Heal(amount)`. Publishes health events. Exposes `EntityId`, `IsDead`. |
| `HealthDebugKeys.cs` | Erika | **Temporary** test helper. J = 10 damage, K = heal 10. Delete when real damage sources exist. |
| `ClickToMoveAnimated.cs` | Erika | Copy of the AI Navigation sample `ClickToMove` that also drives the Animator `walk` bool from agent speed. Left click sets destination (shift-click ignored). Has `InputLocked` (set by the dive). Turns off Animator root motion. |
| `DodgeDive.cs` | Erika | **Double left-click** to dive (`dive` trigger, 5 units over ~1.3s via `agent.Move`). Dives toward the clicked point, but if an `AttackStartedEvent` targets Erika and the click points toward the attacker, dives directly **away** from it. Locks click-to-move during the dive. 1s cooldown. |
| `ChaseAndAttack.cs` | Mutant | NavMeshAgent chase (re-path every 0.2s). In range: stops, faces target, plays attack, **leaps to the target's position recorded at attack start** (so it can be dodged), damages if the target is still in range on touchdown. Publishes `AttackStartedEvent` / `AttackLandedEvent`. Drives animator params `speed` (float), `attack` (trigger), `die` (trigger). Plays death when its own `Health` reaches 0 (listens to `HealthLostEvent`). |
| `ImpactVfxSpawner.cs` | `ImpactVfxSpawner` object | Listens to `AttackLandedEvent`, spawns `Assets/VFX/ImpactVFX.prefab` at the impact point, destroys after 3s. `playOnMiss` toggle. |
| `PlayerController.cs` | (none now) | Original WASD + CharacterController + punch controller. **No longer on Erika** (replaced by NavMeshAgent click-to-move). Still compiles; `punch` animation is unused. |
| `UI/HealthBarUI.cs` | HUD/HealthBar | Fill bar + "45 / 100" text, red/green flash. Filters by `Health.EntityId`. Reads initial health once in `Start`. |
| `UI/PowerUpToastUI.cs` | HUD | "Collected: Speed Boost" toast (2s) and "Power-ups: N" counter. Its `player` field is a `GameObject`; compared via `GetEntityId()`. |
| `PowerUpPickup.cs` | `TestPowerUp` sphere | Trigger pickup, spins. On touch publishes `PowerUpCollectedEvent` for the collider's Rigidbody object (or the collider's own object if there is no Rigidbody; the NavMeshAgent/CharacterController root works). **No reference to the player.** Destroys itself. **A collector needs a collider, and one side of a trigger pair needs a Rigidbody**: Erika has a `CapsuleCollider` + kinematic `Rigidbody` for this (a NavMeshAgent alone has no collider, so pickups silently never fired until this was added). |

Folder rule: `UI/` holds only HUD scripts (`HealthBarUI`, `PowerUpToastUI`); gameplay scripts live in `Assets/Script/`, event code in `Events/`. **Move scripts with `AssetDatabase.MoveAsset` (see `AgentScripts/MoveScripts.cs`) so the GUID and scene references survive**; moving files on disk while Unity is open has caused duplicate-class compile errors twice. If a script seems missing or duplicated, check `Assets/Script/` and `Assets/Script/UI/`.

## Scene contents (`SampleScene`)

- **Erika Archer**: Animator (controller `Assets/Player/Animations/PlayerAnimController.controller`, humanoid avatar), `Health`, `HealthDebugKeys`, `EventLogger`, `NavMeshAgent`, `ClickToMoveAnimated`, `DodgeDive`, `CapsuleCollider` + kinematic `Rigidbody` (needed for trigger pickups). No CharacterController/PlayerController any more.
- **Mutant** (formerly "Robot"; child `MutantMesh`): Animator (`Assets/Mutant/MutantAnimator.controller`), `NavMeshAgent`, `ChaseAndAttack` (target = Erika; attackRange 3, damage 10, cooldown 4, leapStartDelay 0.6, leapDuration 1.1), `Health`.
- **HUD** (Screen Space Overlay canvas, 1920x1080 scaler): `HealthBar` (bottom-left), `PowerUpToast` (top-centre), `PowerUpCounter` (top-right), `ControlsHint` (bottom-right). Plus an `EventSystem` with `InputSystemUIInputModule`.
- **ImpactVfxSpawner**: spawner object with the prefab assigned.
- **TestPowerUp**: sphere with `PowerUpPickup` (SpeedBoost) placed ahead of Erika's start (z ~ 6).
- **RobotNavMesh / HumanNavMesh** (`NavMeshSurface`): two navmesh surfaces for the two agent types; plus level geometry (Floor, walls, Stairs, Arch, Door).

## Animation setup

**Erika** (`PlayerAnimController`): params `walk` (bool), `punch` (trigger), `dive` (trigger). States: idle (default), walk, punch, diveForward, die.
- `dive`: Any State -> diveForward (no exit time), diveForward -> idle on exit time 0.9.
- The controller also has a pre-existing **unconditional Any State -> idle transition** (the user's). It has not caused problems but is odd.
- **`die` is NOT connected** to anything yet. It should trigger when Erika's `Health` hits 0 (listen to `HealthLostEvent` for her id).
- `punch` is unused since `PlayerController` was removed.

**Mutant** (`MutantAnimator`): params `speed` (float), `attack` (trigger), `die` (trigger). States: Idle (default), MutantWalk, JumpAttack, MutantDie.
- Idle <-> Walk on `speed` > / < 0.1; Walk's playback speed is driven by `speed`. Idle/Walk -> JumpAttack on `attack`; JumpAttack -> Idle on exit time 0.95; Any State -> MutantDie on `die`.
- `Mutant Walking.fbx` clip was set to **Loop Time** (it was not looping).
- **Key gotcha:** `Mutant.fbx`'s own avatar is *not* a valid Humanoid (`isHuman == false`) while all its clips are Humanoid, so clips silently did not play. Fix applied: the **scene Mutant's Animator avatar is set to the avatar from `Mutant Walking.fbx`**. If the Mutant is ever made a prefab, set the same avatar there. Do not change `Mutant.fbx` import to "Copy From Other" (tried; it dropped the Animator).
- JumpAttack clip timing (from root curves): takeoff ~0.6s, apex ~1.0s, landing ~1.7s, length 3.7s. Root motion is off; vertical arc comes from the clip, the script only moves horizontally.
- diveForward clip: ~3.6 units of travel over ~1.4s, length 1.63s.

## VFX (`Assets/VFX/`)

`ImpactVFX.prefab`: four particle systems (Flash, Shockwave ring on the ground, Dust, Sparks), URP `Particles/Unlit` materials, generated textures (`SoftCircle.png`, `Ring.png`). All lifetimes < 1.2s. Built procedurally by `AgentScripts/BuildVfx.cs`; edit that script and re-run to regenerate. It looks small from the 18-unit-high game camera; scale the prefab up if wanted.

## Known state / possible next steps

- Hook Erika's **`die`** animation to her death and show a game-over/restart on the HUD (not started). The Mutant stops chasing a dead target but nothing else happens.
- Power-up **effects** do nothing (SpeedBoost/Shield/DamageBoost are just events). A listener on `PowerUpCollectedEvent` is the way to add effects.
- Nothing damages the Mutant yet (its death animation only plays if something calls `TakeDamage` on it).
- The Mutant's hit lands on Erika's exact spot (`landingStandoff` = 0), so they overlap on impact; raise `landingStandoff` to stop short.
- The leap/damage timing was derived from clip curves, not eyeballed. The double-click dive has been **tested by the user with a real mouse** and works. (Claude's own automated checks could only invoke the dive code path directly, because injected input is ignored while the Editor is unfocused.)
- Unrelated noise in the Console: Unity's "Account API did not become accessible" warning.

## Working with this project from the CLI (what worked)

Unity Editor is usually open. Use the `unity-pipeline` skill / `unity command ...` from the project root.

```bash
unity status --until-ready
unity command editor set_auto_tick --enabled true
unity command script recompile ; unity command script recompile_status   # check errors: []
unity command script run --file AgentScripts/X.cs --entry X.Go            # editor-side builder/test scripts
unity command editor.playmode start | stop
unity command console status                                              # consoleErrors must be 0
unity command console get --level all
unity command capture game_view --output-path Screenshots/x.png
```

- `AgentScripts/` (project root, **outside `Assets/`**) holds throwaway editor scripts used to build/wire the scene and to run play-mode tests (`Setup`, `BuildHud`, `BuildVfx`, `WireDive`, `RigAnim`, `*Test*.cs`, ...). They are not part of the game; many are one-shot. Useful reference patterns: `ScanErika.cs` / `ScanMutant.cs` (dump components + animator graph), `BuildVfx.cs`, `BuildHud.cs`. `Screenshots/` holds captures.
- Play Mode tests: drive behaviour from `script run` entry points (`async Task<string>`). **Do not warp agents while an attack coroutine is running** (it fights the warp and gives bogus results); wait ~5s after play starts first.
- Claude cannot inject mouse clicks while the Editor is unfocused; for automated checks call private methods via reflection (see `DodgeTest2.cs`). Real-mouse behaviour (double-click dive) has been confirmed by the user.
- Scene components are added/wired by editor scripts + `SerializedObject`, then `EditorSceneManager.SaveScene`. Remember to save after scene changes.
- Note: with a collider on Erika, click-to-move and dive raycasts can hit her own capsule if the cursor is over her.
- Always finish a change with `console status` (0 errors) and, for runtime behaviour, a Play Mode run.
