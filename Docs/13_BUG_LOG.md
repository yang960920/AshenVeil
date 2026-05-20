# Bug Log

## Format

```text
Bug ID:
Date:
Build:
Severity: P0 / P1 / P2 / P3
Area:
Symptom:
Reproduction Steps:
Expected:
Actual:
Suspected Cause:
Fixed By:
Test Result:
```

## Bugs

### BUG-001 — Enemy contact attack never lands

```text
Bug ID: BUG-001
Date: 2026-05-21
Build: Combat prototype (pre-fix, commit 415b88b)
Severity: P1
Area: Combat / Enemy
Symptom: Enemies touch the player but deal no damage; the player never loses health.
Reproduction Steps: Play 04_Test_Combat and let an enemy reach the player.
Expected: The player takes contact damage while touching an enemy.
Actual: Player health stays full.
Suspected Cause: EnemyController used a fixed-distance check (attackRange = 1.0) between transform centers; with the prefab sizes the centers never came within range.
Fixed By: commit 2956d23 - replaced the distance check with Collision2D-based contact detection.
Test Result: Pass - player takes damage and dies while touching enemies.
```

### BUG-002 — Health runtime state serialized into scene

```text
Bug ID: BUG-002
Date: 2026-05-21
Build: Combat prototype (commit 2956d23)
Severity: P2
Area: Combat / Serialization
Symptom: 04_Test_Combat.unity showed an unexpected modification (isDead) after script changes.
Reproduction Steps: Open the test scene after Health.cs marked currentHealth/isDead as [SerializeField].
Expected: Runtime health state is never written into scene or prefab files.
Actual: The scene recorded an isDead prefab modification.
Suspected Cause: currentHealth and isDead were [SerializeField] for debugging, so Unity serialized runtime state.
Fixed By: commit 7908d5e - made them plain private fields (use Inspector Debug mode to view them at runtime).
Test Result: Pass - the scene no longer records runtime health state.
```

### BUG-003 — Dead player shoved off-screen by enemies

```text
Bug ID: BUG-003
Date: 2026-05-21
Build: Combat prototype (commit 472e5d9)
Severity: P2
Area: Player / Physics
Symptom: After the player dies, enemies keep pushing the body until it leaves the screen.
Reproduction Steps: Play 04_Test_Combat and let enemies kill the player; observe the corpse.
Expected: The dead player stays in place.
Actual: The dead player is continuously pushed away by enemy collisions.
Suspected Cause: The player Rigidbody2D stayed Dynamic after death; zeroing velocity once did not stop repeated collision pushes.
Fixed By: commit 8bd43db - HandleDeath switches the Rigidbody2D to Kinematic; EnemyController stops chasing a dead player.
Test Result: Pass - the dead player stays in place.
```
