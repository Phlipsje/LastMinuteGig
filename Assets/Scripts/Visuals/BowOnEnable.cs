using System;
using UnityEngine;

/// <summary>
/// This is bowing (as in making a bow to the audience). It is purely visual.
/// </summary>
public class BowOnEnable : MonoBehaviour
{
    public event Action BowEvent = delegate { };
    public event Action BowEndedEvent = delegate { };

    protected void OnEnable()
    {
        BowEvent?.Invoke();
    }

    protected void OnDisable()
    {
        BowEndedEvent?.Invoke();
    }
}
