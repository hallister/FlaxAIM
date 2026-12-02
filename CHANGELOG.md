# Changelog

Development releases use tags such as `v0.1` and `v0.2`. During `0.x`, incompatible changes increment
the minor version; compatible additions and fixes use a patch version (for example `v0.2.1`). See [Releasing](docs/Releasing.md).

## [Unreleased]

### Added

- `TriggerChordBlocker`, the opposite of `TriggerChord`: a binding with it triggers only while its chord action is not
  active, so a plain key (B) stays quiet while the same key is pressed under a modifier for another action (Ctrl+B).
- `InputOverrides` for player settings: replace the control a single binding reads (rebinding) without editing the
  IMC asset (a row past the asset's adds a binding, used whole with its own triggers and target, such as a gamepad button for a key-only action), and scale an action's bindings on one device per component (mouse or gamepad sensitivity, invert Y). Set it on
  `InputProcessor.Overrides` or `InputManager.Overrides`; processors recompile when it changes, and several can share one.
- `ModifierScaleByDeltaTime`, which multiplies a value by the frame time, so a stick bound to an action that reads a
  per-frame amount (a look action also bound to the mouse delta) turns at a rate that doesn't depend on the frame rate.
  Modifiers that need the frame time override the new `InputModifier.Modify(Float3, InputActionType, float)`, which the
  processor now calls; by default it calls the overload of the action's dimension, so existing modifiers are unchanged.
- `InputCapture.GamepadButtonDown` for rebinding screens waiting for a gamepad button.
- `InputTrigger.CarryStateFrom`, which custom triggers with their own state override (calling the base) so that state
  survives recompiles.

### Fixed

- Adding or removing a context no longer resets the triggers of bindings that stay mapped. A key held through a context
  change used to read as a new press (`TriggerPressed`) and restart holds (`TriggerHold`); bindings of the same action
  reading the same inputs now keep their triggers' state, even when the binding comes from another context.
- Adding or removing a context no longer renames the Flax virtual inputs of the other contexts' bindings. Names were
  numbered by position, so a context coming or going shifted everything below it, and Flax restarted those axes'
  keyboard smoothing from 0: a movement key held through a tool or weapon switch eased in again as if just pressed.
  Names now come from the binding's context, mapping and row.

## [0.2] - 2026-09-30

### Breaking changes

- Replace `InputActionEntry` with `InputActionMapping`, and its `InputMapping` list with `Inputs`.
- Each `InputMappingEntry` now represents one control selected by `Control`. Replace `UseAxis` and `AxisType`
  with the appropriate `InputControl`, and move axis tuning into `AxisSettings`.
- Remove `InputAxisTarget.Auto`. Set `X`, `Y`, or `Z` explicitly for one-dimensional inputs. Two-dimensional
  controls can fill both components directly. Serialized target numbers have changed; rebuild bindings using
  named controls and targets rather than copying numeric enum values.
- Existing v0.1 IMCs require a one-time manual update. The previous asset format and C# API are not supported.

### Added

- Device and control picker, including directional keys, mouse controls, sticks, D-pad and gamepad triggers.
- Independent modifiers and triggers for each physical input.
- An authoritative `VERSION` file and a script to synchronize, check and tag releases.

### One-time IMC update from v0.1

1. Before updating the plugin, commit or back up the IMCs and record their keys, buttons, axis settings,
   modifiers and triggers. Existing InputAction assets can be retained.
2. Update to v0.2 and open each existing IMC. Its action references remain, but old bindings do not populate
   the new `Inputs` lists. Rebuild those lists using the Device / Control picker. Editing the existing IMC
   preserves its asset ID and references from scenes and scripts.
3. Split combined keyboard/gamepad bindings into separate inputs and reapply modifiers and triggers to each.
   Use `Key Axis` for a positive/negative pair, or `Directional Keys` for WASD. Set one-dimensional targets
   explicitly and restore axis settings. Add sticks and other controls as separate inputs.
4. Save each IMC after rebuilding its bindings and verify gameplay and menu input. The examples IMCs already
   use the new format.

There is no automatic asset conversion or backward compatibility layer. Do not save an old IMC in v0.2
before recording its bindings: unknown legacy fields are discarded on save. Reverting to v0.1 requires
restoring the backed-up IMCs along with the plugin.

For contexts built in C#, replace code like:

```csharp
new InputActionEntry
{
    RuntimeAction = jump,
    InputMapping = [new InputMappingEntry { Key = KeyboardKeys.Spacebar, GamepadButton = GamepadButton.A }],
}
```

with:

```csharp
new InputActionMapping
{
    RuntimeAction = jump,
    Inputs =
    [
        new InputMappingEntry { Control = InputControl.Key, Key = KeyboardKeys.Spacebar },
        new InputMappingEntry { Control = InputControl.GamepadButton, GamepadButton = GamepadButton.A },
    ],
}
```

For a keyboard axis use `Control = InputControl.KeyAxis`, retain `KeyPositive`/`KeyNegative`, set `Target`
explicitly, and replace fields such as `AxisDeadZone` with `AxisSettings = new InputAxisSettings { DeadZone = ... }`.
For a stick use `InputControl.LeftStick` or `RightStick`; use `Axes = InputControlAxes.X` or `Y` to read a single axis,
or the default `XY` for both.

## [0.1] - Baseline

The pre-change `origin/main` commit `3adddeb` is the v0.1 baseline. It retains the original combined bindings
and template `1.0` plugin metadata. The annotated `v0.1` tag identifies this historical version without
rewriting its source metadata.
