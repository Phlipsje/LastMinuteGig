using System;
using UnityEngine;

/// <summary>
/// The sounds the instrument button plays for a given instrument and chord.
/// </summary>
[Serializable]
public class InputMusicClip
{
    public string Name;
    public Instrument Instrument;
    public Chord Chord;
    public AudioClip[] AudioClips;
}
