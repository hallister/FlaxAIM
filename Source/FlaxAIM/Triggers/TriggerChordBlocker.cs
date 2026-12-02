using FlaxAIM.State;

namespace FlaxAIM.Triggers;

/// <summary>
/// Implicit trigger, the opposite of <see cref="TriggerChord"/>: the binding can only trigger while the chord action is
/// not active. Put it on a plain key's binding (B) when another action reads the same key under a modifier (Ctrl+B),
/// so pressing the chord doesn't fire both.
/// </summary>
/// <remarks>
/// It's a <see cref="TriggerChord"/>, so the compiler evaluates the chord action first, as it does for a chord.
/// </remarks>
public class TriggerChordBlocker : TriggerChord
{
    public override EnhancedInputActionState UpdateState(InputProcessor input, InputAction action, float deltaTime, float magnitude)
    {
        var chord = ResolvedChordAction;
        if (chord == null) return EnhancedInputActionState.Triggered;

        var chordState = input.GetActionState(chord);
        var acceptsOngoing = RequiredChordState is EnhancedInputActionState.Started or EnhancedInputActionState.Ongoing;

        var active = chordState == EnhancedInputActionState.Triggered
                     || (acceptsOngoing && chordState == EnhancedInputActionState.Ongoing);

        return active ? EnhancedInputActionState.None : EnhancedInputActionState.Triggered;
    }
}
