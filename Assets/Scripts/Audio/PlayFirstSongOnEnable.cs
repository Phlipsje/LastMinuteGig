using System;
using UnityEngine;

/// <summary>
/// Raises PlaySongEvent when this GameObject is enabled, so a song can be started from an animation.
/// </summary>
public class PlayFirstSongOnEnable : MonoBehaviour
{
    public event Action PlaySongEvent = delegate { };

    protected void OnEnable()
    {
        PlaySongEvent?.Invoke();
    }
}
