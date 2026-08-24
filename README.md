# Test Task Carry & Throw

## Versions

| | |
|---|---|
| Unity | 6000.0.62f1 |
| Mirror | 96.0.1 |
| VContainer | 1.19.0 |

## Setup

Clone, open the folder in Unity 6000.0.62f1, open `Assets/Scenes/Level.unity`. Nothing else to install.

## Run host + client

I used Multiplayer Play Mode for testing in editor or you can build it.
Open `Window > Multiplayer Play Mode`, add one virtual player, then press Play to get two game windows.

Mirror `NetworkManagerHUD` is in the scene.

1. In the first client window press **Host**.
2. In the second client window press **Client**.

**Controls:** `WASD` move, mouse to turn, `E` to carry / throw.

## Run the tests

`Window > General > Test Runner > EditMode > Run All`.

## Server authority

The client only ever sends **intent**: `CmdRequestCarry` and `CmdRequestThrow` carry no arguments. The server picks the target, checks it, and applies the result.
Throw force and direction are computed server-side from `GameConfig` and the carrier's forward vector. The client never supplies either.
**Client positions.** Movement stays client-authoritative, but the server does not trust it and rejects anything faster than `maxValidatedSpeed` and teleported player back to the server's position.

**Replicated state** — three SyncVars on `CharacterNetwork`, written only by the server:

| SyncVar | Meaning |
|---|---|
| `carryingNetId` | who this player is carrying |
| `carriedByNetId` | who is carrying this player |
| `lastThrownTimeStamp` | server time of the last throw, for the cooldown |

## Manual test checklist

Run one host and one client. Do each check from **both** sides.

- Walk out of range of the other player — no prompt.
- Walk within 2 m — `Press E to carry` appears.
- Press `E` — the other player attaches to the carry point;
- The carrier now sees `Press E to throw`.
- The carried player cannot move: their `WASD` does nothing, in either window.
- The carrier walks around — the carried player follows the carry point on both screens.
- Press `E` again — the carried player flies forward and lands; the arc looks the same in both windows.
- The thrown player can move again immediately after landing.
- While being carried, pressing `E` does nothing.
- With a third instance running: while carrying someone, walking up to the third player offers no second carry, and the carried player cannot pick anyone up.
