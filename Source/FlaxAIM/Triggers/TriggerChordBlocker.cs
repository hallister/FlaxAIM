using FlaxAIM.State;

namespace FlaxAIM.Triggers;

/// <summary>
/// Implicit trigger, the opposite of <see cref="TriggerChord"/>: the binding can only trigger while the chord action is
/// not active. Put it on a plain key's binding (B) when another action reads the same key under a modifier (Ctrl+B),
/// so pressing the chord doesn't fire both. With no chord action set it never blocks (the opposite of an unset
/// <see cref="TriggerChord"/>, which never triggers), so an unset blocker doesn't silence the key.
/// <para>
/// It stops blocking as soon as the chord action is released, so a key still held then triggers again. Add a
/// <see cref="TriggerPressed"/> beside it when the key should only act on its own press, not on the modifier's release.
/// </para>
/// </summary>
/// <remarks>
/// It's a <see cref="TriggerChord"/>, so the compiler evaluates the chord action first, as it does for a chord.
/// </remarks>
public class TriggerChordBlocker : TriggerChord
{
    public override EnhancedInputActionState UpdateState(InputProcessor input, InputAction action, float deltaTime, float magnitude)
    {
        return IsChordActive(input) ? EnhancedInputActionState.None : EnhancedInputActionState.Triggered;
    }
}
