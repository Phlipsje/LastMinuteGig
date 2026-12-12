using UnityEngine;
using Random = System.Random;

/// <summary>
/// ScriptableObject holding all input clips, with lookups by instrument and chord or by name.
/// </summary>
public class InputMusicClipLibrary : ScriptableObject
{
    [SerializeField] private InputMusicClip[] inputMusicClips;

    public InputMusicClip GetRandomClip()
    {
        if (inputMusicClips.Length > 0)
        {
            Random random = new Random();

            int randomIndex = random.Next(inputMusicClips.Length);
            return inputMusicClips[randomIndex];
        }

        Debug.LogError($"InputMusicClipLibrary is empty.");
        return null;
    }

    public InputMusicClip GetClipWithInstrumentAndChord(Instrument instrument, Chord chord)
    {
        foreach (var inputMusicClip in inputMusicClips)
        {
            if (inputMusicClip.Instrument == instrument && inputMusicClip.Chord == chord)
            {
                return inputMusicClip;
            }
        }

        Debug.LogError($"No clip found with Instrument: {instrument} and Chord: {chord}");
        return null;
    }

    public InputMusicClip GetClipWithName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        foreach (var inputMusicClip in inputMusicClips)
        {
            if (inputMusicClip.Name == name)
            {
                return inputMusicClip;
            }
        }

        Debug.LogError($"No clip found with name: {name}");
        return null;
    }
}
