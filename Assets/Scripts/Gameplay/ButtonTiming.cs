using System;
using UnityEngine;

/// <summary>
/// A point in a clip (0-1 of its duration) at which a specific button is expected to be pressed.
/// </summary>
[Serializable]
public struct ButtonTiming
{
    [Range(0f, 1f)]
    public float Timing; // in percentage of clip played [0,1]
    public ButtonID ButtonID;
}
