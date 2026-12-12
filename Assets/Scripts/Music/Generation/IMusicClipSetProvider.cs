/// <summary>
/// Supplies the clip sets of a song, where the next set can depend on the player's results so far.
/// </summary>
public interface IMusicClipSetProvider
{
    MusicClipSet GetFirstClipSet();
    MusicClipSet GetNextClipSet(MusicClipResults[] musicClipResults);
}
