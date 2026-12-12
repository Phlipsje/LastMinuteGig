using System;

/// <summary>
/// One step of the tutorial: the text to show and whether and when to advance the tutorial animation.
/// </summary>
[Serializable]
public class TutorialStep
{
    public string Text;
    public bool PlayNextAnimation;
    public float ShowTextAfterSeconds = 0f;
    public float PlayAnimationAfterSeconds = 0f;
}
