using System;

/// <summary>
/// Named sequence of chords, written relative to the key. Each chord becomes one MusicClip in a clip set.
/// </summary>
[Serializable]
public class ChordProgression
{
    public string name;
    [FixEnumNames]public ChordNotation[] chords;
}
