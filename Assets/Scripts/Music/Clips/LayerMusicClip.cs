using System;
using UnityEngine;

/// <summary>
/// Additional audio that can be played on top of the percussion of a MusicClip.
/// </summary>
[Serializable]
public class LayerMusicClip
{
    public string Name;
    public AudioClip AudioClip;
    public float Tempo; /// Measured in BPM.
    public Instrument Instrument;
    public Key Key;
    public Rhythm Rhythm;
    public Chord Chord;

    public double ClipDuration => 60f * RhythmModifierHelper.GetRhythmModifier(Rhythm) / Tempo;
}
